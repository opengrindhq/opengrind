def rotate_string(s: str, goal: str) -> bool:
    # Wrong on purpose: stops at shift n - 2, so it never tries shift n - 1, the last one.
    n = len(s)
    if len(goal) != n:
        return False
    for k in range(n - 1):
        if s[k:] + s[:k] == goal:
            return True
    return False
