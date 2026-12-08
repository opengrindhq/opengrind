from collections import Counter


def can_reorder_doubled(arr):
    count = Counter(arr)
    # Smallest size first: a value can only be paired with a value that is twice as large.
    for value in sorted(count, key=abs):
        if count[value] == 0:
            continue
        if count[2 * value] < count[value]:
            return False
        count[2 * value] -= count[value]
        count[value] = 0
    return True
