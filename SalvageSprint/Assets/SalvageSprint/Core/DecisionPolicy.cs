namespace SalvageSprint.Core
{
    // Week 1 reference: acquire known targets, retain useful work,
    // and respond to the navigation-failure flag supplied by the brain.
    public static class DecisionPolicy
    {
        public const string Label = "Part 1 reference: known, committed, recoverable";

        private static bool IsEligible(Candidate candidate)
        {
            return candidate.Available
                && (candidate.Visible || candidate.Remembered)
                && !candidate.Blocked;
        }

        public static AgentFacts Infer(Observation observation)
        {
            
            if (observation.Carrying)
                return new AgentFacts(true, -1, false);

            foreach (Candidate candidate in observation.Candidates)
            {
                if (candidate.Id == observation.CurrentTargetId
                    && IsEligible(candidate))
                {
                    return new AgentFacts(false, candidate.Id, true);
                }
            }

           
            int nearest = -1;
            float distance = float.PositiveInfinity;
            foreach (Candidate candidate in observation.Candidates)
            {
                if (candidate.Available && (candidate.Visible || candidate.Remembered) && !candidate.Blocked && candidate.DistanceSquared < distance)
                {
                    nearest = candidate.Id;
                    distance = candidate.DistanceSquared;
                }
            }

            return new AgentFacts(false, nearest, false);
        }

        public static Decision Choose(Observation observation) => Choose(Infer(observation));

        public static Decision Choose(AgentFacts facts)
        {
            if (facts.NeedsDelivery)
                return new Decision(TaskKind.Deliver, -1, "Cargo held: return to depot");

            if (!facts.HasUsableTarget)
                return new Decision(TaskKind.Explore, -1,
                    "No eligible known pickup: visit the next survey point");

            string reason = facts.RetainedTarget
                ? "Retain current eligible target"
                : "Nearest eligible known pickup";

            return new Decision(TaskKind.Collect, facts.SelectedTargetId, reason);
        }
    }
}
