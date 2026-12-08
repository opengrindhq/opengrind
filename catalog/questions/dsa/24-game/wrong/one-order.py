from fractions import Fraction


def judge_point24(cards):
    # Wrong on purpose: tries each pair in one order only, so b - a and b / a are never formed.
    return can_reach_24([Fraction(c) for c in cards])


def can_reach_24(values):
    if len(values) == 1:
        return values[0] == 24
    for i in range(len(values)):
        for j in range(i + 1, len(values)):
            a, b = values[i], values[j]
            rest = [values[k] for k in range(len(values)) if k != i and k != j]
            results = [a + b, a - b, a * b]
            if b != 0:
                results.append(a / b)
            for result in results:
                if can_reach_24(rest + [result]):
                    return True
    return False
