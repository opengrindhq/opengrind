def pancake_sort(arr: list[int]) -> list[int]:
    # Wrong on purpose: the flip that brings the largest value to the top is one short.
    cur = list(arr)
    flips = []
    for size in range(len(cur), 1, -1):
        i = cur.index(size)
        if i == size - 1:
            continue
        if i > 0:
            cur[:i] = cur[:i][::-1]
            flips.append(i)
        cur[:size] = cur[:size][::-1]
        flips.append(size)
    return flips
