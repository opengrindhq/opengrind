def number_of_special_chars(word: str) -> int:
    # Wrong on purpose: compares the first small form of each letter instead of the last one.
    first_lower = {}
    first_upper = {}
    for i, ch in enumerate(word):
        if ch.islower():
            first_lower.setdefault(ch, i)
        else:
            first_upper.setdefault(ch, i)
    count = 0
    for ch, pos in first_lower.items():
        upper = ch.upper()
        if upper in first_upper and pos < first_upper[upper]:
            count += 1
    return count
