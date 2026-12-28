def election_outcome(queue: str) -> str:
    # Wrong on purpose: each walk keeps the first supporter it meets and never moves on to a nearer one.
    n = len(queue)
    far = 2 * n + 5
    dist_b = [far] * n
    first_b = -1
    for i, c in enumerate(queue):
        if c == 'B' and first_b < 0:
            first_b = i
        if first_b >= 0:
            dist_b[i] = i - first_b
    dist_a = [far] * n
    first_a = -1
    for i in range(n - 1, -1, -1):
        if queue[i] == 'A' and first_a < 0:
            first_a = i
        if first_a >= 0:
            dist_a[i] = first_a - i
    a = b = 0
    for i, c in enumerate(queue):
        if c == 'A':
            a += 1
        elif c == 'B':
            b += 1
        elif dist_a[i] < dist_b[i]:
            a += 1
        elif dist_b[i] < dist_a[i]:
            b += 1
    if a > b:
        return 'A'
    if b > a:
        return 'B'
    return 'TIE'
