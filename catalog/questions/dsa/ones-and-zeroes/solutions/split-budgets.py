def find_max_form(strs: list[str], m: int, n: int) -> int:
    # best[z][o]: the most strings that fit in z zeros and o ones, using the strings seen so far.
    best = [[0] * (n + 1) for _ in range(m + 1)]
    for s in strs:
        zeros = s.count("0")
        ones = len(s) - zeros
        # Going down on both limits keeps each string to one use: the boxes it reads are not updated yet.
        for z in range(m, zeros - 1, -1):
            left_zeros = z - zeros
            for o in range(n, ones - 1, -1):
                left_ones = o - ones
                leave = best[z][o]
                rest = best[left_zeros][left_ones]
                take = rest + 1
                if take > leave:
                    best[z][o] = take
    return best[m][n]
