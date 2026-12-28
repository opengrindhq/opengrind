def smallest_binary_multiple(n: int) -> str:
    # Wrong on purpose: depth-first search, trying 0 before 1, returns the first multiple of n it reaches.
    start = 1 % n
    seen = {start}
    stack = [(start, '1')]
    while stack:
        r, s = stack.pop()
        if r == 0:
            return s
        with_zero = 10 * r % n
        with_one = (10 * r + 1) % n
        for d, nr in ((1, with_one), (0, with_zero)):
            if nr not in seen:
                seen.add(nr)
                stack.append((nr, s + str(d)))
    return ''
