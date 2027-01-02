class Solution {
    public int longestCommonSubpath(int n, int[][] paths) {
        int shortest = Integer.MAX_VALUE;
        for (int[] p : paths) shortest = Math.min(shortest, p.length);
        for (int length = shortest; length > 0; length--) {
            Set<List<Integer>> common = null;
            for (int[] path : paths) {
                Set<List<Integer>> runs = new HashSet<>();
                for (int i = 0; i + length <= path.length; i++) {
                    List<Integer> run = new ArrayList<>(length);
                    for (int j = i; j < i + length; j++) run.add(path[j]);
                    runs.add(run);
                }
                if (common == null) common = runs;
                else common.retainAll(runs);
            }
            if (!common.isEmpty()) return length;
        }
        return 0;
    }
}
