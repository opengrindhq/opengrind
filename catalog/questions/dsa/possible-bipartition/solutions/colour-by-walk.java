class Solution {
    public boolean possibleBipartition(int n, int[][] dislikes) {
        List<List<Integer>> graph = new ArrayList<>();
        for (int i = 0; i <= n; i++) {
            graph.add(new ArrayList<>());
        }
        for (int[] pair : dislikes) {
            graph.get(pair[0]).add(pair[1]);
            graph.get(pair[1]).add(pair[0]);
        }
        int[] colour = new int[n + 1];
        Arrays.fill(colour, -1);
        for (int start = 1; start <= n; start++) {
            if (colour[start] != -1) {
                continue;
            }
            colour[start] = 0;
            Deque<Integer> queue = new ArrayDeque<>();
            queue.add(start);
            while (!queue.isEmpty()) {
                int person = queue.poll();
                for (int other : graph.get(person)) {
                    if (colour[other] == -1) {
                        colour[other] = 1 - colour[person];
                        queue.add(other);
                    } else if (colour[other] == colour[person]) {
                        return false;
                    }
                }
            }
        }
        return true;
    }
}
