def get_min_swaps(num: str, k: int) -> int:
    def next_arrangement(a: list[str]) -> None:
        # Rewrite a in place as the next larger arrangement of its digits.
        last = len(a) - 1
        i = last - 1
        while a[i] >= a[i + 1]:
            i -= 1
        tail = i + 1
        j = last
        while a[j] <= a[i]:
            j -= 1
        a[i], a[j] = a[j], a[i]
        lo, hi = tail, last
        while lo < hi:
            a[lo], a[hi] = a[hi], a[lo]
            lo += 1
            hi -= 1

    target = list(num)
    for step in range(1, k + 1):
        next_arrangement(target)

    cur = list(num)
    swaps = 0
    for place in range(len(cur)):
        # The nearest copy of the digit the target needs at this place.
        nearest = place
        while cur[nearest] != target[place]:
            nearest += 1
        moves = nearest - place
        for p in range(nearest, place, -1):
            cur[p], cur[p - 1] = cur[p - 1], cur[p]
        swaps += moves
    return swaps
