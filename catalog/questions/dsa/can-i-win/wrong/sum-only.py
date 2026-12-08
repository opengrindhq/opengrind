def can_i_win(max_choosable_integer: int, desired_total: int) -> bool:
    # Wrong on purpose: if all the numbers together reach the target, the first player wins.
    return max_choosable_integer * (max_choosable_integer + 1) // 2 >= desired_total
