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
        // Try every first group, and extend the run as far as k allows.
        for (int i = 0; i < groups; i++) {
            int reach = merged.get(i)[1] + k;  // at most 2 * 10^9, so it fits in an int
            for (int j = i; j < groups; j++) {
                if (merged.get(j)[0] > reach) {
                    break;
                }
                int size = j - i + 1;
                best = Math.max(best, size);
            }
        }
        return groups - best + 1;
    }
}
