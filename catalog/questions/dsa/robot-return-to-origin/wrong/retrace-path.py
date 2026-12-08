def judge_circle(moves):
    # Wrong on purpose: only accepts a walk whose second half undoes the first half in reverse.
    opposite = {"U": "D", "D": "U", "L": "R", "R": "L"}
    n = len(moves)
    return n % 2 == 0 and all(opposite[moves[i]] == moves[n - 1 - i] for i in range(n // 2))
