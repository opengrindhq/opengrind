def make_largest_special(s: str) -> str:
    # Wrong on purpose: puts the longest piece first instead of the largest one.
    pieces = []
    balance = 0
    start = 0
    for i, ch in enumerate(s):
        balance += 1 if ch == "1" else -1
        if balance == 0:
            pieces.append("1" + make_largest_special(s[start + 1:i]) + "0")
            start = i + 1
    pieces.sort(key=len, reverse=True)
    return "".join(pieces)
