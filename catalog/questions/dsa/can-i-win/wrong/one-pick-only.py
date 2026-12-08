def can_i_win(max_choosable_integer: int, desired_total: int) -> bool:
    # Wrong on purpose: only a single pick is considered, so the first player wins only if one number reaches the target.
    return desired_total <= max_choosable_integer
