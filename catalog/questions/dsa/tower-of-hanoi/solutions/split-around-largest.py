def hanoi_moves(n: int) -> list[list[int]]:
    rods = [[], list(range(n, 0, -1)), [], []]  # each rod from bottom to top; there is no rod 0
    moves = []

    def move(src: int, dst: int) -> None:
        rods[dst].append(rods[src].pop())
        moves.append([src, dst])

    def solve(k: int, src: int, dst: int, spare: int) -> None:
        # Move the k smallest disks from src to dst.
        if k == 0:
            return
        solve(k - 1, src, spare, dst)  # clear the smaller disks off disk k, onto the spare rod
        move(src, dst)  # disk k is on top now, and dst holds nothing smaller
        solve(k - 1, spare, dst, src)  # put the smaller disks back on top of disk k

    solve(n, 1, 3, 2)
    return moves
