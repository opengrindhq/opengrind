class Solution {
    public int[] buildOrder(int n, int[][] deps, int target) {
        List<List<Integer>> need = new ArrayList<>();
        List<List<Integer>> dependents = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            need.add(new ArrayList<>());
            dependents.add(new ArrayList<>());
        }
        for (int[] edge : deps) {
            need.get(edge[0]).add(edge[1]);
            dependents.get(edge[1]).add(edge[0]);
        }
        // Collect every package the target needs, directly or through others.
        boolean[] seen = new boolean[n];
        List<Integer> members = new ArrayList<>();
        Deque<Integer> stack = new ArrayDeque<>();
        seen[target] = true;
        members.add(target);
        stack.push(target);
        while (!stack.isEmpty()) {
            int p = stack.pop();
            List<Integer> found = new ArrayList<>(); // packages met for the first time here
            for (int q : need.get(p)) {
                if (!seen[q]) {
                    seen[q] = true;
                    members.add(q);
                    found.add(q);
                }
            }
            for (int q : found) stack.push(q);
        }
        // How many unbuilt packages each member still waits for.
        int[] waiting = new int[n];
        Deque<Integer> ready = new ArrayDeque<>();
        for (int m : members) {
            waiting[m] = need.get(m).size();
            if (waiting[m] == 0) ready.push(m);
        }
        List<Integer> order = new ArrayList<>();
        while (!ready.isEmpty()) {
            int built = ready.pop();
            order.add(built);
            List<Integer> freed = new ArrayList<>(); // packages left with nothing to wait for
            for (int d : dependents.get(built)) {
                if (!seen[d]) continue;
                int left = waiting[d] - 1;
                waiting[d] = left;
                if (left == 0) freed.add(d);
            }
            for (int d : freed) ready.push(d);
        }
        // Each member left unbuilt waits for another left unbuilt, so there is a cycle.
        if (order.size() < members.size()) return new int[0];
        int[] result = new int[order.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = order.get(i);
        }
        return result;
    }
}
