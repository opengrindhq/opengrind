class Solution {
    public int minGroups(int[][] intervals, int k) {
        int[][] ordered = intervals.clone();
        Arrays.sort(ordered, (a, b) -> Integer.compare(a[0], b[0]));
        List<int[]> merged = new ArrayList<>();
        for (int[] iv : ordered) {
            int lo = iv[0], hi = iv[1];
            if (!merged.isEmpty() && lo <= merged.get(merged.size() - 1)[1]) {
                int[] last = merged.get(merged.size() - 1);
                last[1] = Math.max(last[1], hi);
            } else {
                merged.add(new int[] {lo, hi});
            }
        }
        int groups = merged.size();
        int best = 1;
        int j = 0;
        for (int i = 0; i < groups; i++) {
            // Starting where group i ends, the new interval gets as far as reach.
            int reach = merged.get(i)[1] + k;  // at most 2 * 10^9, so it fits in an int
            j = Math.max(j, i);
            while (j + 1 < groups && merged.get(j + 1)[0] <= reach) {
                j++;
            }
            int size = j - i + 1;
            best = Math.max(best, size);
        }
        // Joining best groups into one removes best - 1 groups.
        return groups - best + 1;
    }
}
