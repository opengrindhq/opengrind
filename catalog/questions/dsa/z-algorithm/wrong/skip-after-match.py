def count_occurrences(text: str, pattern: str) -> int:
    # Wrong on purpose: after a match, skip past it, so overlapping occurrences are missed.
    count = 0
    i = 0
    m = len(pattern)
    while i + m <= len(text):
        if text[i:i + m] == pattern:
            count += 1
            i += m
        else:
            i += 1
    return count
