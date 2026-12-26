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
        seen[0] = true;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int node = stack.pop();
            for (int next : neighbours.get(node)) {
                if (!seen[next]) {
                    seen[next] = true;
                    parent[next] = node;
                    stack.push(next);
                }
            }
        }

        int[] answer = new int[n];
        for (int root = 0; root < n; root++) {
            // List the subtree by walking down from its root, never back up through a parent.
            List<Integer> subtree = new ArrayList<>();
            subtree.add(root);
            int count = 0;
            for (int i = 0; i < subtree.size(); i++) {
                int node = subtree.get(i);
                if (labels.charAt(node) == labels.charAt(root)) {
                    count++;
                }
                for (int next : neighbours.get(node)) {
                    if (next != parent[node]) {
                        subtree.add(next);
                    }
                }
            }
            answer[root] = count;
        }
        return answer;
    }
}
