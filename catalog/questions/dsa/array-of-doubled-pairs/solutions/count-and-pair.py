from collections import Counter


def can_reorder_doubled(arr):
    count = Counter(arr)
    # Smallest size first: no value left is small enough to have this one as its double.
    for value in sorted(count, key=abs):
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
