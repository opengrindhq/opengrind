def min_swaps_to_group(data: list[int]) -> int:
    # Wrong on purpose: only the block that starts at the first position is considered.
    t = sum(data)
    return t - sum(data[:t])
