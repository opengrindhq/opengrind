def election_outcome(queue: str) -> str:
    # Wrong on purpose: equal distances go to A instead of leaving the voter neutral.
    n = len(queue)
    far = 2 * n + 5
    dist_b = [far] * n
    last_b = -1
    for i, c in enumerate(queue):
        if c == 'B':
            last_b = i
        if last_b >= 0:
            dist_b[i] = i - last_b
    dist_a = [far] * n
    next_a = -1
    for i in range(n - 1, -1, -1):
        if queue[i] == 'A':
            next_a = i
        if next_a >= 0:
            dist_a[i] = next_a - i
    a = b = 0
    for i, c in enumerate(queue):
        if c == 'A':
            a += 1
        elif c == 'B':
            b += 1
        elif dist_a[i] < far and dist_a[i] <= dist_b[i]:
            a += 1
        elif dist_b[i] < dist_a[i]:
            b += 1
    if a > b:
        return 'A'
    if b > a:
        return 'B'
    return 'TIE'
