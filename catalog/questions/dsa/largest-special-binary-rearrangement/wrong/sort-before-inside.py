def make_largest_special(s: str) -> str:
    # Wrong on purpose: sorts the pieces as they stand, and only then improves what is inside each one.
    pieces = []
    balance = 0
    start = 0
    for i, ch in enumerate(s):
        balance += 1 if ch == "1" else -1
        if balance == 0:
            pieces.append(s[start:i + 1])
            start = i + 1
    pieces.sort(reverse=True)
    return "".join("1" + make_largest_special(piece[1:-1]) + "0" for piece in pieces)
