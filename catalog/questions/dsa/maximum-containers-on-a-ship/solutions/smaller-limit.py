def max_containers(n: int, w: int, max_weight: int) -> int:
    cells = n * n
    allowed = max_weight // w
    most = min(cells, allowed)
    return most
