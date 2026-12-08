def kth_character(k: int, operations: list[int]) -> str:
    # Wrong on purpose: the shift count is never wrapped around the alphabet, so past 'z' it leaves the letters.
    index = k - 1
    shifts = 0
    for i in range(len(operations) - 1, -1, -1):
        half = 1 << i
        if index >= half:
            index -= half
            if operations[i] == 1:
                shifts += 1
    return chr(ord("a") + shifts)
