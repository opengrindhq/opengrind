def min_special_sum(arr: list[int]) -> int:
    total = sum(arr)
    best = None
    first = 0
    for i, x in enumerate(arr):
        # first still holds the sum before i, so the rest of the total is the part from i onward.
        second = total - first
        first += x
        special = first + second
        if best is None or special < best:
            best = special
    return best
