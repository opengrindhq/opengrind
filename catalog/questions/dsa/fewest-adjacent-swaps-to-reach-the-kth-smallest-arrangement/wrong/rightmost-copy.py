def get_min_swaps(num: str, k: int) -> int:
    # Wrong on purpose: bring the rightmost copy of each needed digit forward, not the nearest.
    def next_arrangement(a: list[str]) -> None:
        i = len(a) - 2
        while a[i] >= a[i + 1]:
            i -= 1
        j = len(a) - 1
        while a[j] <= a[i]:
            j -= 1
        a[i], a[j] = a[j], a[i]
        a[i + 1:] = a[i + 1:][::-1]

    target = list(num)
    for _ in range(k):
        next_arrangement(target)

    cur = list(num)
    swaps = 0
    for i in range(len(cur)):
        farthest = len(cur) - 1
        while cur[farthest] != target[i]:
            farthest -= 1
        moves = farthest - i
        for p in range(farthest, i, -1):
            cur[p], cur[p - 1] = cur[p - 1], cur[p]
        swaps += moves
    return swaps
