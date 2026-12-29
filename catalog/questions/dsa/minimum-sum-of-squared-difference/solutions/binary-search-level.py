def min_sum_square_diff(nums1, nums2, k1, k2):
    gaps = [abs(a - b) for a, b in zip(nums1, nums2)]
    moves = k1 + k2

    def cost(level):
        # Steps needed to cut every gap down to `level`. A gap at or below it costs nothing.
        return sum(gap - level for gap in gaps if gap > level)

    to_zero = cost(0)
    if to_zero <= moves:
        return 0
    # Find the lowest level the steps can pay for. A higher level never costs more.
    low, high = 1, max(gaps)
    while low < high:
        mid = (low + high) // 2
        need = cost(mid)
        if need <= moves:
            high = mid
        else:
            low = mid + 1
    level = low
    spent = cost(level)
    left = moves - spent  # always fewer than the gaps at `level`
    at_level = 0
    below = 0  # the squares of the gaps no step touches
    for gap in gaps:
        if gap >= level:
            at_level += 1
        else:
            square = gap * gap
            below += square
    # Each step left over takes one more gap from `level` to one lower.
    lower = level - 1
    stay = at_level - left
    total = below + stay * level * level + left * lower * lower
    return total
