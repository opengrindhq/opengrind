def can_change(start: str, target: str) -> bool:
    # Wrong on purpose: compares only the order of the pieces and never checks which way each one moves.
    return [c for c in start if c != "_"] == [c for c in target if c != "_"]
