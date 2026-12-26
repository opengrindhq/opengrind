def can_be_valid(s: str, locked: str) -> bool:
    reachable = {0}  # the open counts some choice can leave
    for bracket, lock in zip(s, locked):
        if lock == "1":
            steps = [1] if bracket == "(" else [-1]
        else:
            steps = [1, -1]
        reachable = {b + d for b in reachable for d in steps if b + d >= 0}
        if not reachable:
            return False
    return 0 in reachable
