def sum_game(num: str) -> bool:
    half = len(num) // 2
    left_sum = right_sum = 0
    left_marks = right_marks = 0
    for i, ch in enumerate(num):
        if i < half:
            if ch == "?":
                left_marks += 1
            else:
                left_sum += int(ch)
        else:
            if ch == "?":
                right_marks += 1
            else:
                right_sum += int(ch)
    if (left_marks + right_marks) % 2 == 1:
        # Alice makes the last move and can always break the tie.
        return True
    sum_side = 2 * (left_sum - right_sum)
    mark_side = 9 * (right_marks - left_marks)
    return sum_side != mark_side
