def minimum_sum(n, k):
    # Wrong on purpose: k itself is skipped, as if it clashed with something.
    taken = set()
    x = 1
    while len(taken) < n:
        if x != k and (k - x) not in taken:
            taken.add(x)
        x += 1
    return sum(taken)
