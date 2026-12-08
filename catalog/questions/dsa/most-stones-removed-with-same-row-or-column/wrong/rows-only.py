def remove_stones(stones: list[list[int]]) -> int:
    # Wrong on purpose: only rows are treated as links, so stones that share a column are not joined.
    return len(stones) - len({x for x, _ in stones})
