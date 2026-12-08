def kth_node(values: list[int], cycle_start: int, steps: int) -> int:
    # Wrong on purpose: treats the list as a circle of N nodes and wraps the step count from the head.
    return values[steps % len(values)]
