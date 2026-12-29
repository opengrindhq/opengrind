def quadratic_probe_table(n: int, keys: list[int]) -> list[int]:
    table = [-1] * n
    for x in keys:
        home = x % n
        tried = set()
        i = 0
        while True:
            jump = i * i
            slot = (home + jump) % n
            if slot in tried:
                break
            tried.add(slot)
            if table[slot] == -1:
                table[slot] = x
                break
            i += 1
    return table
