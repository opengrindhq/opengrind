from collections import Counter


def max_operations(nums: list[int], k: int) -> int:
    counts = Counter(nums)
    operations = 0
    for x, count_x in counts.items():
        partner = k - x
        count_partner = counts[partner]  # 0 when the partner isn't in the list
        if x == partner:
            pairs = count_x // 2  # each pair takes two copies
        elif x < partner:
            pairs = min(count_x, count_partner)
        else:
            pairs = 0  # counted once, at the smaller value
        operations += pairs
    return operations
