def buddy_strings(s: str, goal: str) -> bool:
    if len(s) != len(goal):
        return False
    diff = []
    for i in range(len(s)):
        if s[i] != goal[i]:
            diff.append(i)
            if len(diff) > 2:
                return False
    if not diff:
        seen = set()
        for ch in s:
            if ch in seen:
                return True
            seen.add(ch)
        return False
    if len(diff) != 2:
        return False
    first, second = diff
    return s[first] == goal[second] and s[second] == goal[first]
