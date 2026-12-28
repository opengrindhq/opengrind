def appeal_sum(s: str) -> int:
    last_seen = [-1] * 26  # where each letter was last seen; -1 means not yet
    ending_here = 0  # total appeal of the substrings that end at the current position
    total = 0
    for i, ch in enumerate(s):
        c = ord(ch) - ord("a")
        last = last_seen[c]
        # Only the substrings that start after the last copy gain a new letter.
        gained = i - last
        ending_here += gained
        last_seen[c] = i
        total += ending_here
    return total
