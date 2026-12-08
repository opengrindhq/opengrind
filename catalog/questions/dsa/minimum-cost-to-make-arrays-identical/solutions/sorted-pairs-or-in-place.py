def min_cost(arr: list[int], brr: list[int], k: int) -> int:
    # Fixing every position where it stands.
    in_place = sum(abs(a - b) for a, b in zip(arr, brr))
    # One rearrangement, cut into single elements, followed by fixing the gaps between sorted pairs.
    rearranged = k + sum(abs(a - b) for a, b in zip(sorted(arr), sorted(brr)))
    return min(in_place, rearranged)
