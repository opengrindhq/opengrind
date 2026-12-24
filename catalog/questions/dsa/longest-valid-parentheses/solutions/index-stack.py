def longest_valid_parentheses(s):
    best = 0
    stack = [-1]  # positions with no partner yet; -1 is the place just before the string
    for i, ch in enumerate(s):
        if ch == "(":
            stack.append(i)
        else:
            stack.pop()
            if not stack:
                # This ')' has no partner, so no later piece can start before it.
                stack.append(i)
            else:
                edge = stack[-1]  # the last bracket with no partner
                length = i - edge
                best = max(best, length)
    return best
