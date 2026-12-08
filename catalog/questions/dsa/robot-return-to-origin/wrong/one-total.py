def judge_circle(moves):
    # Wrong on purpose: one running total for all four letters, so a step up can cancel a step left.
    total = 0
    for move in moves:
        if move in "UR":
            total += 1
        else:
            total -= 1
    return total == 0
