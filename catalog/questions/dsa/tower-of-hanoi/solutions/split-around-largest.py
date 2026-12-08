def hanoi_moves(n: int) -> list[list[int]]:
    moves = []

    def solve(k: int, src: int, dst: int, spare: int) -> None:
        if k == 0:
            return
        solve(k - 1, src, spare, dst)
        moves.append([src, dst])
        solve(k - 1, spare, dst, src)

    solve(n, 1, 3, 2)
    return moves
