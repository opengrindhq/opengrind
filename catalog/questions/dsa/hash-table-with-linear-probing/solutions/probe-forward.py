def build_hash_table(keys: list[int]) -> list[int]:
    m = len(keys)
    # -1 marks an empty slot; every key is non-negative, so it never clashes with a stored key.
    table = [-1] * m
    for key in keys:
        i = key % m
        while table[i] != -1:
            i = (i + 1) % m
        table[i] = key
    return table
