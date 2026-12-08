def min_remove_to_make_valid(s: str) -> str:
    drop = set()
    balance = 0  # open brackets seen and not yet closed
    # Left to right: a closing bracket with no open bracket before it can never match, so it goes.
    for i, c in enumerate(s):
        if c == "(":
            balance += 1
        elif c == ")":
            if balance == 0:
                drop.add(i)
            else:
                balance -= 1
    # Right to left: whatever opening brackets are still unmatched go, rightmost first.
    for i in range(len(s) - 1, -1, -1):
        if balance == 0:
            break
        if s[i] == "(":
            drop.add(i)
            balance -= 1
    return "".join(c for i, c in enumerate(s) if i not in drop)
