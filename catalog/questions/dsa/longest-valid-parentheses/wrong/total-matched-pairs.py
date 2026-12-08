def longest_valid_parentheses(s):
    # Wrong on purpose: counts every pair that can be matched, even when an unmatched bracket sits between them.
    opened = 0
    pairs = 0
    for ch in s:
        if ch == "(":
            opened += 1
        elif opened:
            opened -= 1
            pairs += 1
    return 2 * pairs
