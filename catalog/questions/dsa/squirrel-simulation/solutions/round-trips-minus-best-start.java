class Solution {
    public int minTotalMoves(int height, int width, int[] squirrel, int[] tree, int[][] nuts) {
        int total = 0;
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < nuts.length; i++) {
            int[] nut = nuts[i];
            int toTree = Math.abs(nut[0] - tree[0]) + Math.abs(nut[1] - tree[1]);
            int roundTrip = 2 * toTree;
            total += roundTrip;
            // Going first swaps the trip out from the tree for the walk from the squirrel.
            int walk = Math.abs(nut[0] - squirrel[0]) + Math.abs(nut[1] - squirrel[1]);
            int change = walk - toTree;
            best = Math.min(best, change);
        }
        return total + best;
    }
}
