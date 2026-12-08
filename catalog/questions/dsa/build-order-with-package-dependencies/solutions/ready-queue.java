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
            for (int q : need.get(p)) {
                if (!seen[q]) {
                    seen[q] = true;
                    members.add(q);
                    stack.push(q);
                }
            }
        }
        int[] waiting = new int[n];
        Deque<Integer> ready = new ArrayDeque<>();
        for (int p : members) {
            waiting[p] = need.get(p).size();
            if (waiting[p] == 0) ready.push(p);
        }
        List<Integer> order = new ArrayList<>();
        while (!ready.isEmpty()) {
            int p = ready.pop();
            order.add(p);
            for (int d : dependents.get(p)) {
                if (seen[d] && --waiting[d] == 0) ready.push(d);
            }
        }
        if (order.size() < members.size()) return new int[0];
        int[] result = new int[order.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = order.get(i);
        }
        return result;
    }
}
