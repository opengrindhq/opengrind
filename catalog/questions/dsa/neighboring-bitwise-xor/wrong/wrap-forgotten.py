def does_valid_array_exist(derived: list[int]) -> bool:
    # Wrong on purpose: fills in every bit but never checks the closing entry.
    original = [0]
    for value in derived[:-1]:
        original.append(original[-1] ^ value)
    return True
