def min_steps(s: str, t: str) -> int:
    # Wrong on purpose: only counts the letters s has more of, as if every step went into t.
    counts = [0] * 26
    for letter in s:
        slot = ord(letter) - ord("a")
        counts[slot] += 1
    for letter in t:
        slot = ord(letter) - ord("a")
        counts[slot] -= 1
    return sum(count for count in counts if count > 0)
