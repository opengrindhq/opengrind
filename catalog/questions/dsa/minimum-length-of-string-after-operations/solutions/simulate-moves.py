def minimum_length(s):
    chars = list(s)
    changed = True
    while changed:
        changed = False
        for i in range(len(chars)):
            c = chars[i]
            left = [j for j in range(i) if chars[j] == c]
            right = [j for j in range(i + 1, len(chars)) if chars[j] == c]
            if left and right:
                a, b = left[-1], right[0]
                # Delete the right copy first, so the left index is still valid.
                del chars[b]
                del chars[a]
                changed = True
                break
    return len(chars)
