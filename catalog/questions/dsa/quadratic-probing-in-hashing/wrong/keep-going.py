def quadratic_probe_table(n: int, keys: list[int]) -> list[int]:
    # Wrong on purpose: always allows n tries, and never notices that a slot came up twice.
    table = [-1] * n
    for x in keys:
        home = x % n
        for i in range(n):
            jump = i * i
            slot = (home + jump) % n
            if table[slot] == -1:
                table[slot] = x
                break
    return table
