class Solution {
    public int maxMatching(int n, int m, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) adj.get(e[0]).add(e[1]);
        int[] matchGirl = new int[m + 1];
        int result = 0;
        for (int newcomer = 1; newcomer <= n; newcomer++) {
            boolean[] seen = new boolean[m + 1];
            boolean paired = tryBoy(newcomer, adj, matchGirl, seen);
            if (paired) result++;
        }
        return result;
    }

    private boolean tryBoy(int boy, List<List<Integer>> adj, int[] matchGirl, boolean[] seen) {
        for (int girl : adj.get(boy)) {
            if (seen[girl]) continue;
            seen[girl] = true;
            int partner = matchGirl[girl];
            if (partner == 0 || tryBoy(partner, adj, matchGirl, seen)) {
                matchGirl[girl] = boy;
                return true;
            }
        }
        return false;
    }
}
