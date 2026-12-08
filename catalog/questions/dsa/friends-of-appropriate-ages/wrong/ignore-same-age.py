def num_friend_requests(ages):
    # Wrong on purpose: people of the same age are treated as if they could never ask each other.
    total = 0
    n = len(ages)
    for i in range(n):
        for j in range(n):
            if i == j:
                continue
            x, y = ages[i], ages[j]
            if y == x:
                continue
            if 2 * y <= x + 14 or y > x or (y > 100 and x < 100):
                continue
            total += 1
    return total
