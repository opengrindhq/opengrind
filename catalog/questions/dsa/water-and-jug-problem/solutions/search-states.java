class Solution {
    public boolean canMeasureWater(int x, int y, int target) {
        // A state is how much water stands in each jug. The set keeps it as one number.
        Set<Integer> seen = new HashSet<>();
        Deque<int[]> queue = new ArrayDeque<>();
        seen.add(0);
        queue.add(new int[]{0, 0});
        while (!queue.isEmpty()) {
            int[] state = queue.poll();
            int inX = state[0], inY = state[1];
            int total = inX + inY;
            if (total == target) return true;
            int xToY = Math.min(inX, y - inY);
            int yToX = Math.min(inY, x - inX);
            int[][] moves = {
                {x, inY},
                {inX, y},
                {0, inY},
                {inX, 0},
                {inX - xToY, inY + xToY},
                {inX + yToX, inY - yToX},
            };
            for (int[] next : moves) {
                if (seen.add(next[0] * (y + 1) + next[1])) {
                    queue.add(next);
                }
            }
        }
        return false;
    }
}
