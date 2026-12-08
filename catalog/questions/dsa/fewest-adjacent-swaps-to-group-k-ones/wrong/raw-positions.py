def min_moves(nums: list[int], k: int) -> int:
    # Wrong on purpose: prices each window with the raw positions, so ones already in a row still count as moving.
    pos = [i for i, x in enumerate(nums) if x == 1]
    pref = [0]
    for x in pos:
        pref.append(pref[-1] + x)

    best = None
    for i in range(len(pos) - k + 1):
        mid = i + k // 2
        left = pos[mid] * (mid - i) - (pref[mid] - pref[i])
        right = (pref[i + k] - pref[mid + 1]) - pos[mid] * (i + k - 1 - mid)
        cost = left + right
        if best is None or cost < best:
            best = cost
    return best
