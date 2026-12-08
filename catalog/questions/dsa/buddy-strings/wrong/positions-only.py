def buddy_strings(s: str, goal: str) -> bool:
    if len(s) != len(goal):
        return False
    diff = [i for i in range(len(s)) if s[i] != goal[i]]
    if not diff:
        return len(set(s)) < len(s)
    return len(diff) == 2
