def unique_letter_string(s: str) -> int:
    n = len(s)
    last = [-1] * 26
    total = 0
    for i, ch in enumerate(s):
        c = ord(ch) - 65
        total += (i - last[c]) * (n - i)
        last[c] = i
    return total
