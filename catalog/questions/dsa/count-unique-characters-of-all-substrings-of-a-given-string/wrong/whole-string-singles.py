def unique_letter_string(s: str) -> int:
    n = len(s)
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - 65] += 1
    total = 0
    for i, ch in enumerate(s):
        if counts[ord(ch) - 65] == 1:
            total += (i + 1) * (n - i)
    return total
