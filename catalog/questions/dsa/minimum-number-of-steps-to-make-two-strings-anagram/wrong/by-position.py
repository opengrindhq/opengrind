def min_steps(s, t):
    return sum(1 for a, b in zip(s, t) if a != b)
