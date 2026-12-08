def sum_game(num: str) -> bool:
    half = len(num) // 2
    left, right = num[:half], num[half:]
    left_sum = sum(int(c) for c in left if c != "?")
    right_sum = sum(int(c) for c in right if c != "?")
    left_marks, right_marks = left.count("?"), right.count("?")
    if (left_marks + right_marks) % 2 == 1:
        # Alice makes the last move and can always break the tie.
        return True
    return 2 * (left_sum - right_sum) != 9 * (right_marks - left_marks)
