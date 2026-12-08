def does_valid_array_exist(derived: list[int]) -> bool:
    # Wrong on purpose: rebuilds the chain but never checks the entry that closes the ring.
    original = [0]
    for value in derived[:-1]:
        original.append(original[-1] ^ value)
    return True
