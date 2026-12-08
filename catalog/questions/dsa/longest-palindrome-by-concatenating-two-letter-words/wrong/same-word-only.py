def longest_palindrome(words: list[str]) -> int:
    # Wrong on purpose: only identical words are paired, so a word and its reverse never meet.
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    total = 0
    has_middle = False
    for w, c in counts.items():
        total += (c // 2) * 4
        if w == w[::-1] and c % 2 == 1:
            has_middle = True
    return total + (2 if has_middle else 0)
