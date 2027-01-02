class Solution {
    public int longestCommonSubpath(int n, int[][] paths) {
        int shortest = Integer.MAX_VALUE;
        for (int[] p : paths) shortest = Math.min(shortest, p.length);
        int lo = 0, hi = shortest;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            Set<List<Integer>> common = null;
            for (int[] path : paths) {
                Set<List<Integer>> runs = new HashSet<>();
                for (int i = 0; i + mid <= path.length; i++) {
                    List<Integer> run = new ArrayList<>(mid);
                    for (int j = i; j < i + mid; j++) run.add(path[j]);
                    runs.add(run);
                }
                if (common == null) common = runs;
                else common.retainAll(runs);
            }
            if (!common.isEmpty()) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
}
