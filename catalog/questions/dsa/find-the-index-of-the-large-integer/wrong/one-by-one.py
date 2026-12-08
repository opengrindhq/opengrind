def find_large_index(reader):
    # Wrong on purpose: compares every position with position 0, one call each.
    for i in range(1, reader.length()):
        if reader.compare_sub(i, i, 0, 0) > 0:
            return i
    return 0
