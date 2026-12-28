def max_depth_after_split(seq):
    depth = 0  # pairs open right now
    answer = []
    for c in seq:
        if c == "(":
            level = depth  # pairs already open around it
            depth += 1
        else:
            depth -= 1
            level = depth  # pairs still open around it
        group = level % 2
        answer.append(group)
    return answer
