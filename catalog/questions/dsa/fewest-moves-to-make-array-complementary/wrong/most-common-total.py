from collections import Counter


def min_moves(nums: list[int], limit: int) -> int:
    # Wrong on purpose: it only prices the total that most pairs make now.
    n = len(nums)
    pairs = [sorted((nums[i], nums[n - 1 - i])) for i in range(n // 2)]
    counts = Counter(low + high for low, high in pairs)
    total = max(counts, key=lambda t: (counts[t], -t))
    cost = 0
    for low, high in pairs:
        if low + high != total:
            cost += 1 if low + 1 <= total <= high + limit else 2
    return cost
