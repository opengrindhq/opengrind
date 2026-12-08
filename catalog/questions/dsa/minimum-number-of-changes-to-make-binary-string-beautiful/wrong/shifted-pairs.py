def min_changes(s: str) -> int:
    changes = 0
    for i in range(1, len(s) - 1, 2):
        if s[i] != s[i + 1]:
            changes += 1
    return changes
