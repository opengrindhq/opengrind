def min_moves(nums: list[int], k: int) -> int:
    # The j-th one (counting from 0) ends at some spot t + j in a row, so its shifted position is p - j.
    # Gathering means making all shifted positions in a window equal, and the median is the cheapest target.
    pos = [i for i, x in enumerate(nums) if x == 1]
    adjusted = [p - j for j, p in enumerate(pos)]
    pref = [0]
    for x in adjusted:
        pref.append(pref[-1] + x)

    best = None
    for i in range(len(adjusted) - k + 1):
        mid = i + k // 2
        left = adjusted[mid] * (mid - i) - (pref[mid] - pref[i])
        right = (pref[i + k] - pref[mid + 1]) - adjusted[mid] * (i + k - 1 - mid)
        cost = left + right
        if best is None or cost < best:
            best = cost
    return best
