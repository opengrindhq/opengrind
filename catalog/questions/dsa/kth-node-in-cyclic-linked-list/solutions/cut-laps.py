def kth_node(values: list[int], cycle_start: int, steps: int) -> int:
    n = len(values)
    loop_length = n - cycle_start
    stop = steps
    while stop >= n:
        stop -= loop_length  # one lap less ends on the same node
    return values[stop]
