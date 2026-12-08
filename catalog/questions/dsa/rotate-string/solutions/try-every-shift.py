def rotate_string(s: str, goal: str) -> bool:
    n = len(s)
    if len(goal) != n:
        return False
    for k in range(n):
        if s[k:] + s[:k] == goal:
            return True
    return False
