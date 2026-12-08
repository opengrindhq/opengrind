def min_steps(s, t):
    letters = set(s)
    return sum(1 for ch in t if ch not in letters)
