def minimize_the_difference(mat: list[list[int]], target: int) -> int:
    # Bit t of `reachable` is set when some choice of one number per row adds up to exactly t.
    reachable = 1
    for row in mat:
        next_reachable = 0
        for value in set(row):
            next_reachable |= reachable << value
        reachable = next_reachable
    totals = [t for t in range(reachable.bit_length()) if reachable >> t & 1]
    return min(abs(target - t) for t in totals)
