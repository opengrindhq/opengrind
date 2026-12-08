def min_sum_square_diff(nums1, nums2, k1, k2):
    diffs = [abs(a - b) for a, b in zip(nums1, nums2)]
    moves = k1 + k2

    def cost(level):
        # Moves needed to bring every gap down to `level` (gaps already at or below it cost nothing).
        return sum(d - level for d in diffs if d > level)

    if cost(0) <= moves:
        return 0
    # Find the lowest level the moves can reach. cost() only falls as the level rises, so binary search.
    low, high = 1, max(diffs)
    while low < high:
        mid = (low + high) // 2
        if cost(mid) <= moves:
            high = mid
        else:
            low = mid + 1
    level = low
    left = moves - cost(level)  # always less than the number of gaps at `level`
    result = 0
    at_level = 0
    for d in diffs:
        if d >= level:
            at_level += 1
        else:
            result += d * d
    # Gaps at the level stay there, except `left` of them, which take one more move down.
    return result + (at_level - left) * level * level + left * (level - 1) * (level - 1)
