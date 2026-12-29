def kth_node(values: list[int], cycle_start: int, steps: int) -> int:
    last = len(values) - 1
    node = 0
    for taken in range(1, steps + 1):
        # The last node's link leads back to the start of the loop.
        node = cycle_start if node == last else node + 1
    return values[node]
