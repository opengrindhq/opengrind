def sort_by_bits(arr: list[int]) -> list[int]:
    # Wrong on purpose: sorts on the count of 1 bits alone, so ties keep the input order.
    return sorted(arr, key=lambda x: bin(x).count("1"))
