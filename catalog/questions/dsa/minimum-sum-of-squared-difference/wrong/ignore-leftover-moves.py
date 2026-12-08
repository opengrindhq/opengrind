def min_sum_square_diff(nums1, nums2, k1, k2):
    diffs = [abs(a - b) for a, b in zip(nums1, nums2)]
    moves = k1 + k2

    def cost(level):
        return sum(d - level for d in diffs if d > level)

    low, high = 0, max(diffs)
    while low < high:
        mid = (low + high) // 2
        if cost(mid) <= moves:
            high = mid
        else:
            low = mid + 1
    return sum(min(d, low) ** 2 for d in diffs)
