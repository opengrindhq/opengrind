def can_transform(source: str, target: str) -> bool:
    # Wrong on purpose: checks only that each letter has one consistent target, and ignores loops.
    if len(source) != len(target):
        return False
    needed = {}
    for a, b in zip(source, target):
        if needed.setdefault(a, b) != b:
            return False
    return True
