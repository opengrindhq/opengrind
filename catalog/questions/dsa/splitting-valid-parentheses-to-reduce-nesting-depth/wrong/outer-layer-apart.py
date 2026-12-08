def max_depth_after_split(seq):
    # Wrong on purpose: the outer pair of each top-level block goes to group 0, everything inside to group 1.
    answer = []
    depth = 0
    for c in seq:
        if c == "(":
            answer.append(0 if depth == 0 else 1)
            depth += 1
        else:
            depth -= 1
            answer.append(0 if depth == 0 else 1)
    return answer
