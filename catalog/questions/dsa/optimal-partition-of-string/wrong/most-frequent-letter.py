def partition_string(s: str) -> int:
    # Wrong on purpose: counts only the most frequent letter, as if one letter's cuts settled the rest.
    counts = {}
    for letter in s:
        counts[letter] = counts.get(letter, 0) + 1
    return max(counts.values())
