"""Any line-up that keeps each group in one block and puts every listed item before its item is accepted.
An empty answer is right only when no line-up exists, which the expected empty list already says."""


def check(args, expected, actual):
    n, group, before = args["n"], args["group"], args["before_items"]
    if not expected:
        return actual == []
    if type(actual) is not list or len(actual) != n or sorted(actual) != list(range(n)):
        return False
    pos = [0] * n
    for p, item in enumerate(actual):
        pos[item] = p
    for i in range(n):
        for b in before[i]:
            if pos[b] > pos[i]:
                return False
    # Each group's positions must form one unbroken block. Items without a group are not bound.
    spans = {}
    for item in range(n):
        g = group[item]
        if g == -1:
            continue
        lo, hi, count = spans.get(g, (n, -1, 0))
        spans[g] = (min(lo, pos[item]), max(hi, pos[item]), count + 1)
    for lo, hi, count in spans.values():
        if hi - lo + 1 != count:
            return False
    return True
