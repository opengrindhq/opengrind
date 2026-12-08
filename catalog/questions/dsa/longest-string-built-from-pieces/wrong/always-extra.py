def longest_built_string(x, y, z):
    # Wrong on purpose: always adds the extra piece, even when the AA and BB counts are equal.
    return 2 * (2 * min(x, y) + z + 1)
