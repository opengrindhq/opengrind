def min_characters(a: str, b: str) -> int:
    count_a = [0] * 26
    count_b = [0] * 26
    for ch in a:
        count_a[ord(ch) - ord("a")] += 1
    for ch in b:
        count_b[ord(ch) - ord("a")] += 1
    len_a, len_b = len(a), len(b)
    # Third rule: both strings become the same single letter.
    best = min((len_a - count_a[x]) + (len_b - count_b[x]) for x in range(26))
    at_or_below_a = 0
    at_or_below_b = 0
    # First two rules: a line after letter c separates the strings, one way or the other.
    for c in range(25):
        at_or_below_a += count_a[c]
        at_or_below_b += count_b[c]
        above_a = len_a - at_or_below_a
        above_b = len_b - at_or_below_b
        b_first = above_b + at_or_below_a
        a_first = above_a + at_or_below_b
        best = min(best, a_first, b_first)
        # Every character is at or before the line, so later lines cost the same.
        if above_a == 0 and above_b == 0:
            break
    return best
