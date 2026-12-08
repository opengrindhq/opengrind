def longest_palindrome(s: str) -> int:
    # Wrong on purpose: upper and lower case are treated as the same letter.
    s = s.lower()
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    total = 0
    has_odd = False
    for count in counts.values():
        total += count - count % 2
        if count % 2 == 1:
            has_odd = True
    return total + 1 if has_odd else total
