def soup_servings(n: int) -> float:
    # From 4,800 ml up the answer is within 10^-5 of 1, so there is no need to work it out.
    if n >= 4800:
        return 1.0
    units = -(-n // 25)  # the volume in units of 25 ml, rounded up
    servings = [(4, 0), (3, 1), (2, 2), (1, 3)]  # units of A and of B
    memo = [[None] * (units + 1) for _ in range(units + 1)]

    def prob(a: int, b: int) -> float:
        if a == 0 and b == 0:
            return 0.5  # both empty at the same time: half a win for A
        if a == 0:
            return 1.0
        if b == 0:
            return 0.0
        if memo[a][b] is not None:
            return memo[a][b]
        total = 0.0
        for serve_a, serve_b in servings:
            left_a = max(a - serve_a, 0)  # a serving takes what is left, never more
            left_b = max(b - serve_b, 0)
            chance = prob(left_a, left_b)
            total += chance
        value = 0.25 * total  # each serving is picked with chance one quarter
        memo[a][b] = value
        return value

    answer = prob(units, units)
    return answer
