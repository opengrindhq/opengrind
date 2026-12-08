def pancake_sort(arr: list[int]) -> list[int]:
    # Wrong on purpose: a value already on top is treated as placed, even when it belongs further down.
    cur = list(arr)
    flips = []
    for size in range(len(cur), 1, -1):
        i = cur.index(size)
        if i == size - 1 or i == 0:
            continue
        cur[: i + 1] = cur[: i + 1][::-1]
        flips.append(i + 1)
        cur[:size] = cur[:size][::-1]
        flips.append(size)
    return flips
