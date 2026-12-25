class Solution {
    public int minOperations(int[][] grid, int x) {
        int remainder = grid[0][0] % x;
        List<Integer> steps = new ArrayList<>();
        for (int[] row : grid) {
            for (int v : row) {
                int leftover = v % x;
                // A move never changes a remainder, so these two cells can't meet.
                if (leftover != remainder) return -1;
                steps.add(v / x);
            }
        }
        int low = Collections.min(steps);
        int high = Collections.max(steps);
        int[] needs = new int[steps.size()];
        int best = -1;
        for (int target = low; target <= high; target++) {
            int total = 0;
            for (int i = 0; i < needs.length; i++) {
                needs[i] = Math.abs(steps.get(i) - target);
                total += needs[i];
            }
            if (best == -1 || total < best) best = total;
        }
        return best;
    }
}
