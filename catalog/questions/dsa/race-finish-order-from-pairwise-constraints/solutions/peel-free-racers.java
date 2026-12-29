class Solution {
    public int[] finishOrder(int n, int[][] pairs) {
        List<List<Integer>> behind = new ArrayList<>();
        for (int i = 0; i < n; i++) behind.add(new ArrayList<>());
        int[] ahead = new int[n];
        for (int[] p : pairs) {
            behind.get(p[0]).add(p[1]);
            ahead[p[1]]++;
        }
        Deque<Integer> free = new ArrayDeque<>();
        for (int i = 0; i < n; i++) if (ahead[i] == 0) free.push(i);
        boolean forced = true;
        List<Integer> order = new ArrayList<>();
        while (!free.isEmpty()) {
            if (free.size() > 1) forced = false;
            int racer = free.pop();
            order.add(racer);
            for (int later : behind.get(racer)) {
                if (--ahead[later] == 0) free.push(later);
            }
        }
        if (order.size() < n) return new int[]{0, -1, -1};
        if (!forced) return new int[]{2, -1, -1};
        return new int[]{1, order.get(0), order.get(order.size() - 1)};
    }
}
