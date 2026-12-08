from bisect import bisect_right


def make_array_increasing(arr1: list[int], arr2: list[int]) -> int:
    values = sorted(set(arr2))
    # cheapest[last] is the fewest changes so far, when the array ends with the value last.
    cheapest = {-1: 0}
    for x in arr1:
        after = {}
        for last, ops in cheapest.items():
            if x > last and ops < after.get(x, float("inf")):
                after[x] = ops
            i = bisect_right(values, last)
            if i < len(values) and ops + 1 < after.get(values[i], float("inf")):
                after[values[i]] = ops + 1
        cheapest = after
        if not cheapest:
            return -1
    return min(cheapest.values())
