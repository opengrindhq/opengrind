def second_highest_non_repeated(s: str) -> str:
    # Wrong on purpose: returns the second non-repeated letter in order of appearance, not by value.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    found = 0
    for ch in s:
        if counts[ch] == 1:
            found += 1
            if found == 2:
                return ch
    return ""
