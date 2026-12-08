def find_max_form(strs: list[str], m: int, n: int) -> int:
    # best[z][o]: the most strings that fit into z zeros and o ones.
    best = [[0] * (n + 1) for _ in range(m + 1)]
    for s in strs:
        zeros = s.count("0")
        ones = len(s) - zeros
        # Walking down keeps each string to one use: the cells it reads are not updated yet.
        for z in range(m, zeros - 1, -1):
            row = best[z]
            below = best[z - zeros]
            for o in range(n, ones - 1, -1):
                if below[o - ones] + 1 > row[o]:
                    row[o] = below[o - ones] + 1
    return best[m][n]
