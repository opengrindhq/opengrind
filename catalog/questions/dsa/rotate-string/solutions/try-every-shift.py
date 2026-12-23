def rotate_string(s: str, goal: str) -> bool:
    n = len(s)
    if len(goal) != n:
        return False
    for k in range(n):
        # Shift k: the first k letters have moved behind the rest.
        front = s[:k]
        rest = s[k:]
        shift = rest + front
        if shift == goal:
            return True
    return False
