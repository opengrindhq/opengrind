class Solution {
    public int[] replaceWithDepth(int[] nodes) {
        int[] out = nodes.clone();
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{0, 0});
        int next = 1;
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            out[cur[0]] = cur[1];
            for (int s = 0; s < 2; s++) {
                if (next < nodes.length && nodes[next] != -1) {
                    queue.add(new int[]{next, cur[1] + 1});
                }
                next++;
            }
        }
        return out;
    }
}
