def has_alternating_bits(n: int) -> bool:
    shifted = n >> 1    # every bit now sits under its right neighbour
    x = n ^ shifted     # 1 where a bit differs from its left neighbour; the first bit always gives 1
    above = x + 1       # if x is all ones, the carry clears every one of them
    shared = x & above  # 0 only when x is all ones
    return shared == 0
