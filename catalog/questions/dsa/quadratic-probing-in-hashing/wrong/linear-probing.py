def quadratic_probe_table(n: int, keys: list[int]) -> list[int]:
    # Wrong on purpose: on a collision, step to the next slot instead of the next square offset.
    table = [-1] * n
    for x in keys:
        home = x % n
        for i in range(n):
            slot = (home + i) % n
            if table[slot] == -1:
                table[slot] = x
                break
    return table
