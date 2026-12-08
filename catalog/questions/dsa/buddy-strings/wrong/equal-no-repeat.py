def buddy_strings(s: str, goal: str) -> bool:
    if len(s) != len(goal):
        return False
    if s == goal:
        return len(s) >= 2
    diff = [i for i in range(len(s)) if s[i] != goal[i]]
    if len(diff) != 2:
        return False
    i, j = diff
    return s[i] == goal[j] and s[j] == goal[i]
