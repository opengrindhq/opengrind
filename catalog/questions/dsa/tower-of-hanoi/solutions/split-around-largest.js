function hanoiMoves(n) {
    const moves = [];
    function solve(k, src, dst, spare) {
        if (k === 0) return;
        solve(k - 1, src, spare, dst);
        moves.push([src, dst]);
        solve(k - 1, spare, dst, src);
    }
    solve(n, 1, 3, 2);
    return moves;
}
