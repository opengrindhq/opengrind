def longest_palindrome(words: list[str]) -> int:
    # Wrong on purpose: a palindrome word left without a partner is never placed in the middle.
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    total = 0
    for w, c in counts.items():
        r = w[::-1]
        if w == r:
            total += (c // 2) * 4
        elif w < r:
            total += min(c, counts.get(r, 0)) * 4
    return total
