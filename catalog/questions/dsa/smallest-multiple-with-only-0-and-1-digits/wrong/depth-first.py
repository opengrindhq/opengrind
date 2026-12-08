def smallest_binary_multiple(n: int) -> str:
    # Wrong on purpose: depth-first search, trying 0 before 1, returns the first multiple of n it reaches.
    start = 1 % n
    seen = {start}
    stack = [(start, '1')]
    while stack:
        r, s = stack.pop()
        if r == 0:
            return s
        for d in (1, 0):
            nr = (10 * r + d) % n
            if nr not in seen:
                seen.add(nr)
                stack.append((nr, s + str(d)))
    return ''
