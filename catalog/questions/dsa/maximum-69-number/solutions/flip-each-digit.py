def maximum69_number(num: int) -> int:
    s = str(num)
    best = num
    for i, digit in enumerate(s):
        flipped = "6" if digit == "9" else "9"
        candidate = s[:i] + flipped + s[i + 1:]
        best = max(best, int(candidate))
    return best
