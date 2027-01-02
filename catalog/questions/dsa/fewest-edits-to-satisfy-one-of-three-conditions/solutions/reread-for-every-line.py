from string import ascii_lowercase


def min_characters(a: str, b: str) -> int:
    # Third rule: both strings become the same single letter.
    best = min((len(a) - a.count(x)) + (len(b) - b.count(x)) for x in ascii_lowercase)
    # First two rules: draw a line after one letter, then read both strings against it. No line goes after z.
    for letter in ascii_lowercase[:25]:
        above_a = [i for i, ch in enumerate(a) if ch > letter]
        below_b = [i for i, ch in enumerate(b) if ch <= letter]
        # Each character is on the wrong side for exactly one of the two orders.
        b_first = (len(a) - len(above_a)) + (len(b) - len(below_b))
        a_first = len(above_a) + len(below_b)
        best = min(best, a_first, b_first)
        # Every character is at or before the line, so later lines cost the same.
        if len(above_a) == 0 and len(below_b) == len(b):
            break
    return best
