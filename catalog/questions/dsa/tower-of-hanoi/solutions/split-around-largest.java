class Solution {
    private List<Deque<Integer>> rods;
    private List<List<Integer>> moves;

    public List<List<Integer>> hanoiMoves(int n) {
        rods = new ArrayList<>(); // each rod from bottom to top; there is no rod 0
        for (int rod = 0; rod <= 3; rod++) rods.add(new ArrayDeque<>());
        for (int disk = n; disk > 0; disk--) rods.get(1).addLast(disk);
        moves = new ArrayList<>();
        solve(n, 1, 3, 2);
        return moves;
    }

    private void move(int src, int dst) {
        rods.get(dst).addLast(rods.get(src).removeLast());
        moves.add(Arrays.asList(src, dst));
    }

    // Move the k smallest disks from src to dst.
    private void solve(int k, int src, int dst, int spare) {
        if (k == 0) return;
        solve(k - 1, src, spare, dst); // clear the smaller disks off disk k, onto the spare rod
        move(src, dst); // disk k is on top now, and dst holds nothing smaller
        solve(k - 1, spare, dst, src); // put the smaller disks back on top of disk k
    }
}
