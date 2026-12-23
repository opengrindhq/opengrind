def max_value(values: list[int], weights: list[int], capacity: int) -> int:
    def fill(room: int) -> int:
        # The most value that fits in `room`. Putting nothing in is allowed, and worth 0.
        most = 0
        for value, weight in zip(values, weights):
            if weight <= room:
                left = room - weight
                rest = fill(left)  # the most the room left can hold
                total = rest + value
                most = max(most, total)
        return most

    result = fill(capacity)
    return result
