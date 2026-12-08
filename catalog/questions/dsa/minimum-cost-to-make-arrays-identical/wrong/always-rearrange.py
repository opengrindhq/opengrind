def min_cost(arr: list[int], brr: list[int], k: int) -> int:
    # Wrong on purpose: always pay for one rearrangement, even when the lists already match in place.
    return k + sum(abs(a - b) for a, b in zip(sorted(arr), sorted(brr)))
