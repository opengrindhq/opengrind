def min_swaps(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: assumes every misplaced loop is a pair of positions.
    mismatched = sum(1 for x, y in zip(a, b) if x != y)
    return mismatched // 2
