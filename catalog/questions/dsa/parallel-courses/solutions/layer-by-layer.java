class Solution {
    public int minimumSemesters(int n, int[][] relations) {
        List<List<Integer>> graph = new ArrayList<>();
        for (int c = 0; c <= n; c++) graph.add(new ArrayList<>());
        int[] indegree = new int[n + 1];
        for (int[] r : relations) {
            graph.get(r[0]).add(r[1]);
            indegree[r[1]]++;
        }
        List<Integer> ready = new ArrayList<>();
        for (int c = 1; c <= n; c++) {
            if (indegree[c] == 0) ready.add(c);
        }
        int semesters = 0, taken = 0;
        while (!ready.isEmpty()) {
            semesters++;
            List<Integer> nextReady = new ArrayList<>();
            for (int c : ready) {
                taken++;
                for (int d : graph.get(c)) {
                    indegree[d]--;
                    if (indegree[d] == 0) nextReady.add(d);
                }
            }
            ready = nextReady;
        }
        return taken == n ? semesters : -1;
    }
}
