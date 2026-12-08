def maximum_subsequence_count(text, pattern):
    # Wrong on purpose: the letter with more copies is taken to be the better one to add, so the smaller gain is kept.
    first, second = pattern[0], pattern[1]
    pairs = 0
    seen_first = 0
    seen_second = 0
    for ch in text:
        if ch == second:
            pairs += seen_first
            seen_second += 1
        if ch == first:
            seen_first += 1
    return pairs + min(seen_first, seen_second)
