def maximum_subsequence_count(text, pattern):
    first, second = pattern[0], pattern[1]
    pairs = 0         # matches already in the text
    seen_first = 0    # copies of the first letter so far
    seen_second = 0   # copies of the second letter so far
    for ch in text:
        # Check the second letter before counting the first, so one position never pairs with itself.
        if ch == second:
            pairs += seen_first
            seen_second += 1
        if ch == first:
            seen_first += 1
    # A first letter at the start pairs with every second letter; a second letter at the end pairs with every first.
    from_start = pairs + seen_second
    from_end = pairs + seen_first
    best = max(from_start, from_end)
    return best
