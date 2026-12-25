def max_score(s: str) -> int:
    n = len(s)
    best = 0
    for cut in range(1, n):  # the left part is the first `cut` characters
        zeros_left = 0
        ones_right = 0
        for i in range(n):
            if i < cut and s[i] == "0":
                zeros_left += 1
            elif i >= cut and s[i] == "1":
                ones_right += 1
        score = zeros_left + ones_right
        best = max(best, score)
    return best
