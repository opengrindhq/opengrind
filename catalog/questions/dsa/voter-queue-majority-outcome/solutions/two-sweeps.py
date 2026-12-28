def election_outcome(queue: str) -> str:
    n = len(queue)
    far = float('inf')  # more than any real distance: no supporter on that side
    dist_b = [far] * n
    last_b = -1
    for i, c in enumerate(queue):
        if c == 'B':
            last_b = i
        if last_b >= 0:
            gap_b = i - last_b
            dist_b[i] = gap_b
    dist_a = [far] * n
    next_a = -1
    for i in range(n - 1, -1, -1):
        if queue[i] == 'A':
            next_a = i
        if next_a >= 0:
            gap_a = next_a - i
            dist_a[i] = gap_a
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
