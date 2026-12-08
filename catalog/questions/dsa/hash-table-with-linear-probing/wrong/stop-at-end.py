def build_hash_table(keys: list[int]) -> list[int]:
    # Wrong on purpose: the walk stops at the last slot instead of wrapping, and a key that finds no free slot is dropped.
    m = len(keys)
    table = [-1] * m
    for key in keys:
        i = key % m
        while table[i] != -1 and i < m - 1:
            i += 1
        if table[i] == -1:
            table[i] = key
    return table
