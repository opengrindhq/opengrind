def kth_node(values: list[int], cycle_start: int, steps: int) -> int:
    n = len(values)
    if steps < n:
        return values[steps]
    return values[cycle_start + (steps - cycle_start) % (n - cycle_start)]
