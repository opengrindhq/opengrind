def minimize_the_difference(mat: list[list[int]], target: int) -> int:
    # Bit t of `reachable` is set when some choice of one number per row adds up to exactly t.
    reachable = 1
    for row in mat:
        next_reachable = 0
        for value in set(row):
            moved = reachable << value  # every total so far, with this value added
            next_reachable |= moved
        reachable = next_reachable
    best = float("inf")
    for total in range(reachable.bit_length()):
        if reachable >> total & 1:
            gap = abs(target - total)
            best = min(best, gap)
    return best
