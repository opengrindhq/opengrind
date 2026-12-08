def can_reorder_doubled(arr):
    # Wrong on purpose: keeps one entry per distinct value, so repeated values lose their extra copies.
    present = set(arr)
    for value in sorted(arr, key=abs):
        if value not in present:
            continue
        if 2 * value not in present:
            return False
        present.discard(value)
        present.discard(2 * value)
    return True
