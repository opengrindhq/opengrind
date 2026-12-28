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
        in_b = max(depth - 1, 0)  # pairs open in group 1 after this bracket
        answer.append(group)
    return answer
