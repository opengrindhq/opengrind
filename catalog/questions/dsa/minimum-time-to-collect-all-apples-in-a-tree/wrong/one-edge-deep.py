def min_time(n: int, edges: list[list[int]], has_apple: list[bool]) -> int:
    # Wrong on purpose: an edge is walked only when one of its two ends holds an apple.
    return 2 * sum(1 for a, b in edges if has_apple[a] or has_apple[b])
