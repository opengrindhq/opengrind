from collections import Counter


def can_reorder_doubled(arr):
    # Wrong on purpose: the same counting, but in plain ascending order of value instead of size.
    count = Counter(arr)
    for value in sorted(count):
        if count[value] == 0:
            continue
        if count[2 * value] < count[value]:
            return False
        count[2 * value] -= count[value]
        count[value] = 0
    return True
