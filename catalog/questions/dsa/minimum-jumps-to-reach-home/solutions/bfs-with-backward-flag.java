class Solution {
    public int minimumJumps(int[] forbidden, int a, int b, int x) {
        int limit = 6000;
        Set<Integer> banned = new HashSet<>();
        for (int spot : forbidden) {
            banned.add(spot);
        }
        boolean[][] seen = new boolean[limit + 1][2];
        Deque<int[]> queue = new ArrayDeque<>();
        seen[0][0] = true;
        queue.add(new int[] {0, 0, 0});
        while (!queue.isEmpty()) {
            int[] current = queue.poll();
            int pos = current[0], cameBack = current[1], steps = current[2];
            if (pos == x) {
                return steps;
            }
            int forward = pos + a;
            if (forward <= limit && !banned.contains(forward) && !seen[forward][0]) {
                seen[forward][0] = true;
                queue.add(new int[] {forward, 0, steps + 1});
            }
            int backward = pos - b;
            if (cameBack == 0 && backward >= 0 && !banned.contains(backward) && !seen[backward][1]) {
                seen[backward][1] = true;
                queue.add(new int[] {backward, 1, steps + 1});
            }
        }
        return -1;
    }
}
