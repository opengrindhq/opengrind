class Solution {
    public int minReorder(int n, int[][] connections) {
        List<List<int[]>> adjacent = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adjacent.add(new ArrayList<>());
        }
        for (int index = 0; index < connections.length; index++) {
            int a = connections[index][0], b = connections[index][1];
            adjacent.get(a).add(new int[]{b, index});
            adjacent.get(b).add(new int[]{a, index});
        }
        int changes = 0;
        for (int index = 0; index < connections.length; index++) {
            // Cut this road, then see whether city 0 is still joined to the road's start city.
            int a = connections[index][0];
            Set<Integer> reached = new HashSet<>();
            reached.add(0);
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(0);
            while (!stack.isEmpty()) {
                int city = stack.pop();
                for (int[] link : adjacent.get(city)) {
                    int nxt = link[0], road = link[1];
                    if (road != index && !reached.contains(nxt)) {
                        reached.add(nxt);
                        stack.push(nxt);
                    }
                }
            }
            if (reached.contains(a)) {
                changes++;
            }
        }
        return changes;
    }
}
