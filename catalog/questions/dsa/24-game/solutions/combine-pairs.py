from fractions import Fraction


def judge_point24(cards):
    return can_reach_24([Fraction(c) for c in cards])


def can_reach_24(values):
    if len(values) == 1:
        return values[0] == 24
    for i in range(len(values)):
        for j in range(len(values)):
            if i == j:
                continue
            a, b = values[i], values[j]
            rest = [values[k] for k in range(len(values)) if k != i and k != j]
            # Visiting both (i, j) and (j, i) covers a - b and b - a, and a / b and b / a.
            results = [a + b, a - b, a * b]
            if b != 0:
                results.append(a / b)
            for result in results:
                if can_reach_24(rest + [result]):
                    return True
    return False
