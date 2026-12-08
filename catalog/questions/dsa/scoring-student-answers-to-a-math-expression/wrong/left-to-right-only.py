def score_of_students(s, answers):
    # Wrong on purpose: the only other order counted is applying the operators strictly left to right.
    nums = [int(c) for c in s[0::2]]
    ops = s[1::2]
    total = 0
    term = nums[0]
    for m in range(len(ops)):
        if ops[m] == "*":
            term *= nums[m + 1]
        else:
            total += term
            term = nums[m + 1]
    correct = total + term
    left_to_right = nums[0]
    for m in range(len(ops)):
        left_to_right = left_to_right * nums[m + 1] if ops[m] == "*" else left_to_right + nums[m + 1]
    score = 0
    for a in answers:
        if a == correct:
            score += 5
        elif a == left_to_right:
            score += 2
    return score
