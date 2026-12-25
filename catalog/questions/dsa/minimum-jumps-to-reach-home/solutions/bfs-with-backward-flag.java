class Solution {
    public int minimumJumps(int[] forbidden, int a, int b, int x) {
        // Spots above this are never needed: every input value is at most 2000.
        int limit = 6000;
        Set<Integer> banned = new HashSet<>();
        for (int spot : forbidden) {
            banned.add(spot);
        }
        // jumps[back][spot]: fewest jumps to land on spot, or -1. back is 1 when the last jump went backward.
        int[][] jumps = new int[2][limit + 1];
        Arrays.fill(jumps[0], -1);
        Arrays.fill(jumps[1], -1);
        jumps[0][0] = 0;
        Deque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[] {0, 0});
        while (!queue.isEmpty()) {
            int[] current = queue.poll();
            int spot = current[0], back = current[1];
            int steps = jumps[back][spot];
            int nextSteps = steps + 1;
            int ahead = spot + a;
            int behind = spot - b;
            if (spot == x) {
                return steps;
            }
            if (ahead <= limit && !banned.contains(ahead) && jumps[0][ahead] == -1) {
                jumps[0][ahead] = nextSteps;
                queue.add(new int[] {ahead, 0});
            }
            if (back == 0 && behind >= 0 && !banned.contains(behind) && jumps[1][behind] == -1) {
                jumps[1][behind] = nextSteps;
                queue.add(new int[] {behind, 1});
            }
        }
        return -1;
    }
}
