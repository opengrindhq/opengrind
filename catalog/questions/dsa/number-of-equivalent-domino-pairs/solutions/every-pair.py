def num_equiv_domino_pairs(dominoes):
    total = 0
    for i in range(len(dominoes)):
        for j in range(i + 1, len(dominoes)):
            a, b = dominoes[i]
            c, d = dominoes[j]
            if (a == c and b == d) or (a == d and b == c):
                total += 1
    return total
