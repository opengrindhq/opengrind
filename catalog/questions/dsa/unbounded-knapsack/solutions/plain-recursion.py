def max_value(values: list[int], weights: list[int], capacity: int) -> int:
    def best(room: int) -> int:
        # Try every item that fits as the next pick, then solve the smaller bag.
        options = [0]
        for value, weight in zip(values, weights):
            if weight <= room:
                options.append(value + best(room - weight))
        return max(options)

    return best(capacity)
