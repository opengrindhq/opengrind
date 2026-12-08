def can_transform(start: str, result: str) -> bool:
    # Wrong on purpose: keeps the order of the L and R letters but ignores which way each one may move.
    return [c for c in start if c != "X"] == [c for c in result if c != "X"]
