def longest_valid_parentheses(s):
    best = 0
    stack = [-1]  # positions of unmatched '(', with -1 marking the start before the first character
    for i, ch in enumerate(s):
        if ch == "(":
            stack.append(i)
        else:
            stack.pop()
            if not stack:
                # Unmatched ')': nothing before it can join a group, so it becomes the new base.
                stack.append(i)
            else:
                best = max(best, i - stack[-1])
    return best
