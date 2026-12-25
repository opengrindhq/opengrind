def make_array_increasing(arr1: list[int], arr2: list[int]) -> int:
    # cheapest[last] is the fewest changes so far, when the array ends with the value last.
    cheapest = {-1: 0}
    for x in arr1:
        after = {}
        for last, ops in cheapest.items():
            if x > last and ops < after.get(x, float("inf")):
                after[x] = ops
            for value in arr2:
                if value > last and ops + 1 < after.get(value, float("inf")):
                    after[value] = ops + 1
        cheapest = after
        if not cheapest:
            return -1
    return min(cheapest.values())
