class Solution {
    public int minGroups(int[][] intervals, int k) {
        int[][] items = intervals.clone();
        Arrays.sort(items, (a, b) -> Integer.compare(a[0], b[0]));
        List<int[]> merged = new ArrayList<>();
        for (int[] iv : items) {
            if (!merged.isEmpty() && iv[0] <= merged.get(merged.size() - 1)[1]) {
                int[] last = merged.get(merged.size() - 1);
                last[1] = Math.max(last[1], iv[1]);
            } else {
                merged.add(new int[] {iv[0], iv[1]});
            }
        }
        int groups = merged.size();
        int best = 1;
        int j = 0;
        for (int i = 0; i < groups; i++) {
            j = Math.max(j, i);
            while (j + 1 < groups && merged.get(j + 1)[0] - merged.get(i)[1] <= k) {
                j++;
            }
            best = Math.max(best, j - i + 1);
        }
        return groups - best + 1;
    }
}
