def max_frequency(nums: list[int], k: int) -> int:
    values = sorted(nums)
    left = 0
    total = 0
    best = 0
    for right, target in enumerate(values):
        total += target
        size = right - left + 1
        # The steps to raise every value in the window to the target, its largest value.
        cost = target * size - total
        while cost > k:
            total -= values[left]
            left += 1
            size -= 1
            cost = target * size - total
        best = max(best, size)
    return best
