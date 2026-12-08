def max_score(s: str) -> int:
    ones_right = s.count("1")
    zeros_left = 0
    best = 0
    for k in range(len(s) - 1):
        # The cut moves past s[k], so that character moves from the right part to the left part.
        if s[k] == "0":
            zeros_left += 1
        else:
            ones_right -= 1
        best = max(best, zeros_left + ones_right)
    return best
