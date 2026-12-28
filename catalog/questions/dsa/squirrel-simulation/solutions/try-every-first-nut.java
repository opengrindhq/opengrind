class Solution {
    public int minTotalMoves(int height, int width, int[] squirrel, int[] tree, int[][] nuts) {
        int best = Integer.MAX_VALUE;
        for (int first = 0; first < nuts.length; first++) {
            int[] moves = new int[nuts.length]; // the moves spent on each nut when nuts[first] is collected first
            for (int i = 0; i < nuts.length; i++) {
                int[] other = nuts[i];
                int toTree = Math.abs(other[0] - tree[0]) + Math.abs(other[1] - tree[1]);
                moves[i] = 2 * toTree;
            }
            int[] nut = nuts[first];
            int walk = Math.abs(nut[0] - squirrel[0]) + Math.abs(nut[1] - squirrel[1]);
            int carry = Math.abs(nut[0] - tree[0]) + Math.abs(nut[1] - tree[1]);
            moves[first] = walk + carry;
            int total = 0;
            for (int cost : moves) {
                total += cost;
            }
            best = Math.min(best, total);
        }
        return best;
    }
}
