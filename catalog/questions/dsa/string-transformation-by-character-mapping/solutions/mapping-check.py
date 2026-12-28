def can_transform(source: str, target: str) -> bool:
    if len(source) != len(target):
        return False
    needed = {}
    for a, b in zip(source, target):
        if needed.setdefault(a, b) != b:
            return False
    if source == target:
        return True
    # A letter the target never uses is free to park on. With none, a loop can't be opened.
    used = set(target)
    spare = 26 - len(used)
    return spare > 0
