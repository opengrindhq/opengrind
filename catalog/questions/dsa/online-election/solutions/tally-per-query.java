class TopVotedCandidate {
    private final int[] persons;
    private final int[] times;

    public TopVotedCandidate(int[] persons, int[] times) {
        this.persons = persons;
        this.times = times;
    }

    public int q(int t) {
        // Replay the votes cast by time t, from the first one, for every query.
        Map<Integer, Integer> counts = new HashMap<>();
        int lead = -1, leadCount = 0;
        int i = 0;
        while (i < times.length && times[i] <= t) {
            int p = persons[i];
            int count = counts.merge(p, 1, Integer::sum);
            // A tie goes to this candidate, because this vote is the newest one.
            if (count >= leadCount) {
                lead = p;
                leadCount = count;
            }
            i++;
        }
        return lead;
    }
}
