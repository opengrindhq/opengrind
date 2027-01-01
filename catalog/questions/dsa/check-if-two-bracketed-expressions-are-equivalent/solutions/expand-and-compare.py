def check_equivalent(s1: str, s2: str) -> bool:
    kept = []  # for each expression, the letters whose total is not 0
    for expr in (s1, s2):
        totals = {}
        groups = [1]  # the sign of every open bracket, the innermost last
        pending = 1  # the sign in front of the next letter or bracket
        for ch in expr:
            if ch == "+":
                continue
            if ch == "-":
                pending = -pending
            elif ch == "(":
                groups.append(groups[-1] * pending)
                pending = 1
            elif ch == ")":
                groups.pop()
                pending = 1
            else:
                sign = groups[-1] * pending
                totals[ch] = totals.get(ch, 0) + sign
                pending = 1
        kept.append({letter: total for letter, total in totals.items() if total != 0})
    return kept[0] == kept[1]
