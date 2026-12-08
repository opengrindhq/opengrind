def max_depth_after_split(seq):
    depth = 0
    answer = []
    for c in seq:
        if c == "(":
            answer.append(depth % 2)
            depth += 1
        else:
            depth -= 1
            answer.append(depth % 2)
    return answer
