def can_change(start: str, target: str) -> bool:
    # Wrong on purpose: pairs pieces in order but insists that each one moves at least a step.
    a = [(i, c) for i, c in enumerate(start) if c != "_"]
    b = [(j, c) for j, c in enumerate(target) if c != "_"]
    if len(a) != len(b):
        return False
    for (i, c), (j, d) in zip(a, b):
        if c != d:
            return False
        if c == "L" and j >= i:
            return False
        if c == "R" and j <= i:
            return False
    return True
