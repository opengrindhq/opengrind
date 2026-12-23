from itertools import product


def check_valid_string(s: str) -> bool:
    stars = s.count("*")
    for picks in product(("(", ")", ""), repeat=stars):  # picks[k] is how the k-th star is read
        k = 0
        depth = 0
        depths = []  # how many brackets are open after each character
        balanced = True
        for ch in s:
            if ch == "*":
                ch = picks[k]
                k += 1
            if ch == "(":
                depth += 1
            elif ch == ")":
                depth -= 1
            depths.append(depth)
            if depth < 0:  # a close bracket with nothing to close
                balanced = False
                break
        if balanced and depth == 0:
            return True
    return False
