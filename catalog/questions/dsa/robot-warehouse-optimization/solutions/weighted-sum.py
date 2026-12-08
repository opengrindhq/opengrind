def min_pickup_cost(packages: list[int]) -> int:
    n = len(packages)
    from_front = sum((i + 2) * p for i, p in enumerate(packages))
    from_back = sum(packages) * (n + 1)
    return min(from_front, from_back)
