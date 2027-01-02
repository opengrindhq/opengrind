def maximum_subsequence_count(text, pattern):
    first, second = pattern[0], pattern[1]
    best = 0
    # Slot k sits just before position k. The last slot sits after the whole text.
    for slot in range(len(text) + 1):
        with_first = text[:slot] + first + text[slot:]
        with_second = text[:slot] + second + text[slot:]
        copies_first = count_copies(with_first, first, second)
        copies_second = count_copies(with_second, first, second)
        best = max(best, copies_first, copies_second)
    return best


def count_copies(s, first, second):
    copies = 0
    seen_first = 0
    for ch in s:
        # Check the second letter before counting the first, so one position never pairs with itself.
        if ch == second:
            copies += seen_first
        if ch == first:
            seen_first += 1
    return copies
