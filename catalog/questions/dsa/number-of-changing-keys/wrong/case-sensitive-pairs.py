def count_key_changes(s: str) -> int:
    # Wrong on purpose: a capital and a small letter count as two different keys.
    changes = 0
    for i in range(1, len(s)):
        before = s[i - 1]
        letter = s[i]
        if letter != before:
            changes += 1
    return changes
