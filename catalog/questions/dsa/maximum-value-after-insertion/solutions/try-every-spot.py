def max_value(n: str, x: int) -> str:
    digit = str(x)
    negative = n[0] == "-"
    start = 1 if negative else 0
    best = ""
    for i in range(start, len(n) + 1):
        candidate = n[:i] + digit + n[i:]
        # Every candidate has the same length, so comparing them as text compares their sizes.
        better = candidate < best if negative else candidate > best
        if best == "" or better:
            best = candidate
    return best
