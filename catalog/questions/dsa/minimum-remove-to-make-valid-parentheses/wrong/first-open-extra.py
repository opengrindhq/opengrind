def min_remove_to_make_valid(s: str) -> str:
    # Wrong on purpose: the extra opening brackets are taken from the left instead of the right.
    drop = set()
    balance = 0
    for i, c in enumerate(s):
        if c == "(":
            balance += 1
        elif c == ")":
            if balance == 0:
                drop.add(i)
            else:
                balance -= 1
    extra = balance
    for i, c in enumerate(s):
        if extra == 0:
            break
        if c == "(" and i not in drop:
            drop.add(i)
            extra -= 1
    return "".join(c for i, c in enumerate(s) if i not in drop)
