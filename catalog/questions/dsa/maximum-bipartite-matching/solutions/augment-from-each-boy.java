class Solution {
    public int maxMatching(int n, int m, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) adj.get(e[0]).add(e[1]);
        int[] matchGirl = new int[m + 1];
        int result = 0;
        for (int boy = 1; boy <= n; boy++) {
            boolean[] seen = new boolean[m + 1];
            if (tryBoy(boy, adj, matchGirl, seen)) result++;
        }
        return result;
    }

    private boolean tryBoy(int boy, List<List<Integer>> adj, int[] matchGirl, boolean[] seen) {
        for (int girl : adj.get(boy)) {
            if (seen[girl]) continue;
            seen[girl] = true;
            if (matchGirl[girl] == 0 || tryBoy(matchGirl[girl], adj, matchGirl, seen)) {
                matchGirl[girl] = boy;
                return true;
            }
        }
        return false;
    }
}
