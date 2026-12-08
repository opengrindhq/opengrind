def longest_valid_parentheses(s):
    # Wrong on purpose: one pass from the left only, so runs with unmatched '(' at the end are missed.
    best = 0
    opened = closed = 0
    for ch in s:
        if ch == "(":
            opened += 1
        else:
            closed += 1
        if closed > opened:
            opened = closed = 0
        elif opened == closed:
            best = max(best, 2 * closed)
    return best
