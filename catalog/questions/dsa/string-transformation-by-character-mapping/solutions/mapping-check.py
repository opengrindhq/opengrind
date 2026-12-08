def can_transform(source: str, target: str) -> bool:
    if len(source) != len(target):
        return False
    needed = {}
    for a, b in zip(source, target):
        if needed.setdefault(a, b) != b:
            return False
    if source == target:
        return True
    # With all 26 letters in the target, no letter is free to hold a loop together.
    return len(set(target)) < 26
