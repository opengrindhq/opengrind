def kth_node(values: list[int], cycle_start: int, steps: int) -> int:
    n = len(values)
    if steps < n:
        return values[steps]  # the walk ends before it follows the link back
    loop_length = n - cycle_start
    past = steps - cycle_start  # steps taken after reaching the loop
    offset = past % loop_length  # whole laps change nothing
    stop = cycle_start + offset
    return values[stop]
