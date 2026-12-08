def max_containers(n: int, w: int, max_weight: int) -> int:
    return min(n * n, max_weight // w)
