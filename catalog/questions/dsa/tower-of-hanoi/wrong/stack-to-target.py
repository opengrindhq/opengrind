def hanoi_moves(n: int) -> list[list[int]]:
    # Wrong on purpose: the smaller stack goes straight to the target rod.
    rods = [[], list(range(n, 0, -1)), [], []]
    moves = []

    def move(src: int, dst: int) -> None:
        if rods[src]:  # the plan can ask for a disk that isn't there
            rods[dst].append(rods[src].pop())
        moves.append([src, dst])

    def solve(k: int, src: int, dst: int, spare: int) -> None:
        if k == 0:
            return
        solve(k - 1, src, dst, spare)
        move(src, dst)
        solve(k - 1, spare, dst, src)

    solve(n, 1, 3, 2)
    return moves
