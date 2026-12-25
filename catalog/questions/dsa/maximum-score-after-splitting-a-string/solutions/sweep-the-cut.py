def max_score(s: str) -> int:
    total_ones = s.count("1")
    zeros_left = 0
    ones_right = total_ones  # before the first cut, every character is on the right
    best = 0
    for cut in range(1, len(s)):  # stops while the right part still holds a character
        c = s[cut - 1]  # the character the cut passes: it moves from the right part to the left
        if c == "0":
            zeros_left += 1
        else:
            ones_right -= 1
        score = zeros_left + ones_right
        best = max(best, score)
    return best
