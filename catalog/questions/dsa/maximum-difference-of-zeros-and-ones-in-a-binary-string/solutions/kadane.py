def max_diff(s: str) -> int:
    first = 1 if s[0] == '0' else -1
    current = first  # the best score of a substring that ends at place i
    best = first
    for i in range(1, len(s)):
        worth = 1 if s[i] == '0' else -1
        # A substring that ends here either extends the best one before it or starts fresh at this character.
        extended = current + worth
        current = max(worth, extended)
        best = max(best, current)
    return best
