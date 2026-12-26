def is_array_special(nums: list[int]) -> bool:
    parities = [value % 2 for value in nums]
    for i in range(1, len(parities)):
        prev_parity = parities[i - 1]
        cur_parity = parities[i]
        same_parity = prev_parity == cur_parity
        if same_parity:
            return False
    return True
