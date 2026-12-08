from itertools import product


def check_valid_string(s: str) -> bool:
    stars = s.count("*")
    for picks in product(("(", ")", ""), repeat=stars):
        picks = iter(picks)
        depth = 0
        balanced = True
        for ch in s:
            if ch == "*":
                ch = next(picks)
            if ch == "(":
                depth += 1
            elif ch == ")":
                depth -= 1
                if depth < 0:
                    balanced = False
                    break
        if balanced and depth == 0:
            return True
    return False
