def score_of_parentheses(s: str) -> int:
    # Wrong on purpose: every closing bracket scores, not only the one that ends a bare pair.
    score, depth = 0, 0
    for ch in s:
        if ch == "(":
            depth += 1
        else:
            depth -= 1
            worth = 1 << depth
            score += worth
    return score
