def make_array_increasing(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: a changed value takes the first arr2 value in the given order that fits, not the smallest.
    cheapest = {-1: 0}
    for x in arr1:
        after = {}
        for last, ops in cheapest.items():
            if x > last and ops < after.get(x, float("inf")):
                after[x] = ops
            fit = next((v for v in arr2 if v > last), None)
            if fit is not None and ops + 1 < after.get(fit, float("inf")):
                after[fit] = ops + 1
        cheapest = after
        if not cheapest:
            return -1
    return min(cheapest.values())
