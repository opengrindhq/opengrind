def longest_palindrome(words: list[str]) -> int:
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    total = 0
    has_middle = False
    for w, c in counts.items():
        r = w[::-1]
        if w == r:
            total += (c // 2) * 4
            if c % 2 == 1:
                has_middle = True
        elif w < r:
            total += min(c, counts.get(r, 0)) * 4
    return total + (2 if has_middle else 0)
