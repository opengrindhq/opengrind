def minimum_sum(n, k):
    # Wrong on purpose: a value equal to half of k is skipped, as if it clashed with itself.
    taken = set()
    total = 0
    x = 1
    while len(taken) < n:
        partner = k - x
        if partner != x and partner not in taken:
            taken.add(x)
            total += x
        x += 1
    return total
