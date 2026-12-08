def can_reorder_doubled(arr):
    rest = sorted(arr, key=abs)
    while rest:
        small = rest.pop(0)
        if 2 * small not in rest:
            return False
        rest.remove(2 * small)
    return True
