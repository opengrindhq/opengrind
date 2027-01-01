def count_key_changes(s: str) -> int:
    changes = 0
    for i in range(1, len(s)):
        before = s[i - 1].lower()
        key = s[i].lower()
        if key != before:
            changes += 1
    return changes
