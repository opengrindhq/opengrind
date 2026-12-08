def longest_palindrome_length(s: str) -> int:
    # Wrong on purpose: accepts only substrings where every digit appears an even number of times.
    first_seen = {0: 0}
    mask = 0
    best = 0
    for end, ch in enumerate(s, 1):
        mask ^= 1 << int(ch)
        if mask in first_seen:
            best = max(best, end - first_seen[mask])
        else:
            first_seen[mask] = end
    return best
