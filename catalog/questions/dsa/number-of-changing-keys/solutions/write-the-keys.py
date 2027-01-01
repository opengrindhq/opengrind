def count_key_changes(s: str) -> int:
    keys = []
    for letter in s:
        keys.append(letter.lower())  # x and X both become x, the key they share
    changes = 0
    for i in range(1, len(keys)):
        before = keys[i - 1]
        key = keys[i]
        if key != before:
            changes += 1
    return changes
