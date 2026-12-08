def min_remove_to_make_valid(s: str) -> str:
    # Wrong on purpose: drops closing brackets with nothing open before them, but never drops an opening bracket.
    out = []
    balance = 0
    for c in s:
        if c == "(":
            balance += 1
            out.append(c)
        elif c == ")":
            if balance == 0:
                continue
            balance -= 1
            out.append(c)
        else:
            out.append(c)
    return "".join(out)
