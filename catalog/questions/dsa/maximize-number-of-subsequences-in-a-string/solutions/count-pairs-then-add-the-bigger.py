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
    # Adding the first letter at the start gains seen_second matches; adding the second at the end gains seen_first.
    return pairs + max(seen_first, seen_second)
