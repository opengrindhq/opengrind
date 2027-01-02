def min_moves(nums: list[int], k: int) -> int:
    pos = [p for p, x in enumerate(nums) if x == 1]
    # The one at position p has j ones before it, so the other p - j cells before it are zeros.
    zeros = [p - j for j, p in enumerate(pos)]
    pref = [0]  # pref[j] is the total of the first j counts
    for z in zeros:
        pref.append(pref[-1] + z)

    best = None
    for i in range(len(zeros) - k + 1):
        mid = i + k // 2
        level = zeros[mid]  # the middle one stays where it is
        left_count = mid - i
        right_count = i + k - 1 - mid
        left_sum = pref[mid] - pref[i]
        right_sum = pref[i + k] - pref[mid + 1]
        left = level * left_count - left_sum  # swaps for the ones before the middle
        right = right_sum - level * right_count  # swaps for the ones after it
        cost = left + right
        if best is None or cost < best:
            best = cost
    return best
