def can_reorder_doubled(arr):
    # Wrong on purpose: a set holds each value once, so repeated values lose their extra copies.
    present = set(arr)
    for value in sorted(arr, key=abs):
        if value not in present:
            continue
        twice = 2 * value
        if twice not in present:
            return False
        present.discard(value)
        present.discard(twice)
    return True
