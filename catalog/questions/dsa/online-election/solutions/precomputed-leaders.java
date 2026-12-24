class TopVotedCandidate {
    private final int[] times;
    private final int[] leaders;

    public TopVotedCandidate(int[] persons, int[] times) {
        this.times = times;
        this.leaders = new int[persons.length];
        Map<Integer, Integer> counts = new HashMap<>();
        int lead = -1;
        int leadCount = 0;
        for (int i = 0; i < persons.length; i++) {
            int p = persons[i];
            int count = counts.merge(p, 1, Integer::sum);
            // A tie goes to this candidate, because this vote is the newest one.
            if (count >= leadCount) {
                lead = p;
                leadCount = count;
            }
            leaders[i] = lead;
        }
    }

    public int q(int t) {
        // The last vote cast at or before t decides the leader at time t. It is always between lo and hi.
        int lo = 0, hi = times.length - 1;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (times[mid] <= t) lo = mid;
            else hi = mid - 1;
        }
        return leaders[lo];
    }
}
