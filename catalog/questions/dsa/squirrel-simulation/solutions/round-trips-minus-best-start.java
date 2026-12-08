class Solution {
    public int minTotalMoves(int height, int width, int[] squirrel, int[] tree, int[][] nuts) {
        int total = 0;
        int best = Integer.MAX_VALUE;
        for (int[] nut : nuts) {
            int toTree = Math.abs(nut[0] - tree[0]) + Math.abs(nut[1] - tree[1]);
            total += 2 * toTree;
            int change = Math.abs(nut[0] - squirrel[0]) + Math.abs(nut[1] - squirrel[1]) - toTree;
            best = Math.min(best, change);
        }
        return total + best;
    }
}
