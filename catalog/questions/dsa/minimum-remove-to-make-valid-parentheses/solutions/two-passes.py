def min_remove_to_make_valid(s: str) -> str:
    drop = set()
    balance = 0  # open brackets seen and not yet closed
    # Left to right: a closing bracket that finds none waiting has no partner, so drop it.
    for i, c in enumerate(s):
        if c == "(":
            balance += 1
        elif c == ")":
            if balance == 0:
                drop.add(i)
            else:
                balance -= 1
    extra = balance  # opening brackets that are too many
    # Right to left: drop that many, rightmost first.
    for i in range(len(s) - 1, -1, -1):
        if extra == 0:
            break
        if s[i] == "(":
            drop.add(i)
            extra -= 1
    return "".join(c for i, c in enumerate(s) if i not in drop)
