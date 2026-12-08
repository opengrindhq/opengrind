class Solution {
    public boolean isUniqueOrder(int n, int[][] relations) {
        List<List<Integer>> tallerThan = new ArrayList<>();
        for (int i = 0; i < n; i++) tallerThan.add(new ArrayList<>());
        int[] above = new int[n];
        for (int[] r : relations) {
            tallerThan.get(r[0]).add(r[1]);
            above[r[1]]++;
        }
        Deque<Integer> ready = new ArrayDeque<>();
        for (int p = 0; p < n; p++)
            if (above[p] == 0) ready.add(p);
        int placed = 0;
        while (!ready.isEmpty()) {
            if (ready.size() > 1) return false;
            int p = ready.poll();
            placed++;
            for (int q : tallerThan.get(p)) {
                if (--above[q] == 0) ready.add(q);
            }
        }
        return placed == n;
    }
}
