def sort_by_bits(arr: list[int]) -> list[int]:
    # Wrong on purpose: sorts on the bit length of each value instead of its count of 1 bits.
    return sorted(arr, key=lambda x: (x.bit_length(), x))
