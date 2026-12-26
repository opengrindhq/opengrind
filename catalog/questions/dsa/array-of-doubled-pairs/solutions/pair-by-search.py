def can_reorder_doubled(arr):
    order = sorted(arr, key=abs)
    rest = list(order)
    while rest:
        small = rest.pop(0)
        twice = 2 * small
        if twice not in rest:
            return False
        rest.remove(twice)
    return True
