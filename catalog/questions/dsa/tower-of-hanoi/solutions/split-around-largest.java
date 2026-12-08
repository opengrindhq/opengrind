class Solution {
    public List<List<Integer>> hanoiMoves(int n) {
        List<List<Integer>> moves = new ArrayList<>();
        solve(n, 1, 3, 2, moves);
        return moves;
    }

    private void solve(int k, int src, int dst, int spare, List<List<Integer>> moves) {
        if (k == 0) return;
        solve(k - 1, src, spare, dst, moves);
        moves.add(Arrays.asList(src, dst));
        solve(k - 1, spare, dst, src, moves);
    }
}
