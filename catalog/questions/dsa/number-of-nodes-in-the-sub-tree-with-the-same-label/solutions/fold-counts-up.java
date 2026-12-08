class Solution {
    public int[] countSubTrees(int n, int[][] edges, String labels) {
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            neighbours.add(new ArrayList<>());
        }
        for (int[] edge : edges) {
            neighbours.get(edge[0]).add(edge[1]);
            neighbours.get(edge[1]).add(edge[0]);
        }

        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int size = 0;
        seen[0] = true;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int node = stack.pop();
            order[size++] = node;
            for (int next : neighbours.get(node)) {
                if (!seen[next]) {
                    seen[next] = true;
                    parent[next] = node;
                    stack.push(next);
                }
            }
        }

        int[][] counts = new int[n][26];
        int[] answer = new int[n];
        for (int i = size - 1; i >= 0; i--) {
            int node = order[i];
            int letter = labels.charAt(node) - 'a';
            counts[node][letter] += 1;
            answer[node] = counts[node][letter];
            if (parent[node] != -1) {
                for (int c = 0; c < 26; c++) {
                    counts[parent[node]][c] += counts[node][c];
                }
            }
        }
        return answer;
    }
}
