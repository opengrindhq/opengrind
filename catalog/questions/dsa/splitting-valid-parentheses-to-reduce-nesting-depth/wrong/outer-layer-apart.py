def max_depth_after_split(seq):
    # Wrong on purpose: the outer pair of each top-level block goes to group 0, everything inside to group 1.
    depth = 0
    answer = []
    for c in seq:
        if c == "(":
            level = depth
            depth += 1
        else:
            depth -= 1
            level = depth
        group = 0 if level == 0 else 1
        answer.append(group)
    return answer
