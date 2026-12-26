def num_equiv_domino_pairs(dominoes):
    total = 0
    for i in range(len(dominoes) - 1):
        for j in range(i + 1, len(dominoes)):
            a, b = dominoes[i]
            c, d = dominoes[j]
            as_written = a == c and b == d
            turned = a == d and b == c
            matches = as_written or turned
            if matches:
                total += 1
    return total
