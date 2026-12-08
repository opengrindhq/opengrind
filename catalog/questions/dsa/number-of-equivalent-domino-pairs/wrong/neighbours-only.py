def num_equiv_domino_pairs(dominoes):
    # Wrong on purpose: only each domino and the one right after it are compared.
    total = 0
    for i in range(len(dominoes) - 1):
        a, b = dominoes[i]
        c, d = dominoes[i + 1]
        if (a == c and b == d) or (a == d and b == c):
            total += 1
    return total
