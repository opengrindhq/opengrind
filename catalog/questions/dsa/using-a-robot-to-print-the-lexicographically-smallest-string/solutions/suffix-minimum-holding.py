def robot_with_string(s):
    n = len(s)
    suffix_min = ["{"] * (n + 1)  # "{" sorts after every lowercase letter, so it never blocks a write
    for i in range(n - 1, -1, -1):
        suffix_min[i] = min(s[i], suffix_min[i + 1])
    holding = []
    paper = []
    for i, c in enumerate(s):
        holding.append(c)
        while holding and holding[-1] <= suffix_min[i + 1]:
            paper.append(holding.pop())
    return "".join(paper)
