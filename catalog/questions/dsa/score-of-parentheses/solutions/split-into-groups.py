def score_of_parentheses(s: str) -> int:
    total, depth, start = 0, 0, 0
    for i, ch in enumerate(s):
        depth += 1 if ch == "(" else -1
        if depth == 0:
            inner = s[start + 1 : i]
            total += 1 if inner == "" else 2 * score_of_parentheses(inner)
            start = i + 1
    return total
