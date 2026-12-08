def make_largest_special(s: str) -> str:
    # Wrong on purpose: sorts the top-level pieces but leaves what is inside each piece as it is.
    pieces = []
    balance = 0
    start = 0
    for i, ch in enumerate(s):
        balance += 1 if ch == "1" else -1
        if balance == 0:
            pieces.append(s[start:i + 1])
            start = i + 1
    pieces.sort(reverse=True)
    return "".join(pieces)
