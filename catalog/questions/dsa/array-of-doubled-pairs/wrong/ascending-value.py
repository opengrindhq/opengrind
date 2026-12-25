from collections import Counter


def can_reorder_doubled(arr):
    # Wrong on purpose: the same counting, but in plain ascending order of value instead of size.
    count = Counter()
    for x in arr:
        count[x] += 1
    order = sorted(count)
    for value in order:
        copies = count[value]
        if copies == 0:
            continue
        twice = 2 * value
        doubles = count[twice]
        if doubles < copies:
            return False
        count[twice] = doubles - copies
        count[value] = 0
    return True
