def max_prefix_sum(a: list[int], k: int) -> int:
    return sum(sorted(a, reverse=True)[:k])
