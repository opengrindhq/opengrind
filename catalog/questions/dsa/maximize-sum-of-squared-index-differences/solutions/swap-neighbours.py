def max_squared_index_sum(x: list[int]) -> int:
    order = list(x)
    total = sum((v - i) ** 2 for i, v in enumerate(order))
    right = 1
    while right < len(order):
        left = right - 1
        first, second = order[left], order[right]
        diff = second - first
        if diff > 0:  # the larger value sits later: swap the two
            order[left], order[right] = second, first
            total += 2 * diff
            right = max(left, 1)  # the pair before may now be wrong
        else:
            right += 1
    return total
