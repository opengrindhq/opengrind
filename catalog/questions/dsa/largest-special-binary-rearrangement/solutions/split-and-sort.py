def make_largest_special(s: str) -> str:
    if not s:
        return ""
    pieces = []
    balance = 0
    start = 0
    for i, ch in enumerate(s):
        balance += 1 if ch == "1" else -1
        if balance == 0:
            piece = s[start:i + 1]
            inside = make_largest_special(piece[1:-1])
            pieces.append("1" + inside + "0")
            start = i + 1
    ordered = sorted(pieces, reverse=True)
    result = "".join(ordered)
    return result
