def robot_with_string(s):
    # Wrong on purpose: a held letter goes out only when it is strictly smaller than everything still to come.
    n = len(s)
    suffix_min = ["{"] * (n + 1)
    for i in range(n - 1, -1, -1):
        suffix_min[i] = min(s[i], suffix_min[i + 1])
    holding = []
    paper = []
    for i, c in enumerate(s):
        holding.append(c)
        while holding and holding[-1] < suffix_min[i + 1]:
            paper.append(holding.pop())
    return "".join(paper)
