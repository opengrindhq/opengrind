def rotate_string(s: str, goal: str) -> bool:
    # Wrong on purpose: tries the shifts from 0 up to one less than the length, missing the last one.
    n = len(s)
    if len(goal) != n:
        return False
    for k in range(n - 1):
        if s[k:] + s[:k] == goal:
            return True
    return False
