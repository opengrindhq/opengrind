def minimum_sum(n, k):
    # Wrong on purpose: a value equal to half of k is skipped, as if it clashed with itself.
    taken = set()
    x = 1
    while len(taken) < n:
        if 2 * x != k and (k - x) not in taken:
            taken.add(x)
        x += 1
    return sum(taken)
