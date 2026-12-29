class Solution {
    public int[] maxTargetNodes(int[][] edges1, int[][] edges2) {
        int[] colour1 = colourTree(edges1);
        int[] colour2 = colourTree(edges2);
        int[] sizes1 = new int[2];
        int[] sizes2 = new int[2];
        for (int c : colour1) sizes1[c]++;
        for (int c : colour2) sizes2[c]++;
        // Joining i to a node of the second tree counts the group that node is not in. So join the smaller group.
        int bestGain = Math.max(sizes2[0], sizes2[1]);
        int[] answer = new int[colour1.length];
        for (int i = 0; i < colour1.length; i++) {
            int own = sizes1[colour1[i]];
            answer[i] = own + bestGain;
        }
        return answer;
    }

    // Gives each node group 0 or 1 so that every edge joins the two groups. Node 0 is in group 0.
    private static int[] colourTree(int[][] edges) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] colour = new int[n];
        Arrays.fill(colour, -1);
        colour[0] = 0;
        int[] queue = new int[n];
        int head = 0;
        int tail = 0;
        queue[tail++] = 0;
        while (head < tail) {
            int v = queue[head++];
            for (int u : adj.get(v)) {
                if (colour[u] < 0) {
                    colour[u] = 1 - colour[v];
                    queue[tail++] = u;
                }
            }
        }
        return colour;
    }
}
