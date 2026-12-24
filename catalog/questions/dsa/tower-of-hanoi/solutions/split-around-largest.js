function hanoiMoves(n) {
    const rods = [[], [], [], []]; // each rod from bottom to top; there is no rod 0
    for (let disk = n; disk > 0; disk--) rods[1].push(disk);
    const moves = [];

    function move(src, dst) {
        rods[dst].push(rods[src].pop());
        moves.push([src, dst]);
    }

    // Move the k smallest disks from src to dst.
    function solve(k, src, dst, spare) {
        if (k === 0) return;
        solve(k - 1, src, spare, dst); // clear the smaller disks off disk k, onto the spare rod
        move(src, dst); // disk k is on top now, and dst holds nothing smaller
        solve(k - 1, spare, dst, src); // put the smaller disks back on top of disk k
    }

    solve(n, 1, 3, 2);
    return moves;
}
