def can_transform(source: str, target: str) -> bool:
    # Wrong on purpose: makes each needed move in reading order, so letters that still have to move get mixed together.
    if len(source) != len(target):
        return False
    needed = dict(zip(source, target))
    current = source
    for a, b in needed.items():
        current = current.replace(a, b)
    return current == target
