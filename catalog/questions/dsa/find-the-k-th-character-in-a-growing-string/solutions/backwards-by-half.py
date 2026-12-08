def kth_character(k: int, operations: list[int]) -> str:
    index = k - 1  # zero-based position
    shifts = 0
    # Before operation i the word has 2^i letters. A position in the newer half came from the older half,
    # shifted once more when the operation was a 1.
    for i in range(len(operations) - 1, -1, -1):
        half = 1 << i
        if index >= half:
            index -= half
            if operations[i] == 1:
                shifts += 1
    return chr(ord("a") + shifts % 26)
