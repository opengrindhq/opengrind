def score_of_parentheses(s: str) -> int:
    score, depth = 0, 0
    for i, ch in enumerate(s):
        if ch == "(":
            depth += 1
        else:
            depth -= 1
            if s[i - 1] == "(":
                worth = 1 << depth  # doubled once for each pair still open around it
                score += worth
    return score
