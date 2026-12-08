def appeal_sum(s: str) -> int:
    last_seen = [-1] * 26
    ending_here = 0  # total appeal of the substrings that end at the current position
    total = 0
    for i, ch in enumerate(s):
        c = ord(ch) - ord("a")
        # Substrings that start after the last copy of this letter gain it as a new distinct letter.
        ending_here += i - last_seen[c]
        last_seen[c] = i
        total += ending_here
    return total
