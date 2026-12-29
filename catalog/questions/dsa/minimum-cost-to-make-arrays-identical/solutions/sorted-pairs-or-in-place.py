def min_cost(arr: list[int], brr: list[int], k: int) -> int:
    # Plan one: keep the order and fix every position where it stands.
    in_place = 0
    for spot in zip(arr, brr):
        x, y = spot
        gap = abs(x - y)
        in_place += gap
    # Plan two: pay k once, cut arr into single elements, and fix the gaps between sorted pairs.
    sorted_arr = sorted(arr)
    sorted_brr = sorted(brr)
    rearranged = k
    for pair in zip(sorted_arr, sorted_brr):
        a, b = pair
        pair_gap = abs(a - b)
        rearranged += pair_gap
    return min(in_place, rearranged)
