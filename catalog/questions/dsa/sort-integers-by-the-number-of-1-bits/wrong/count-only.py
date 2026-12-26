def sort_by_bits(arr: list[int]) -> list[int]:
    # Wrong on purpose: sorts on the count of 1 bits alone, so ties keep the input order.
    def key(x):
        ones = bin(x).count("1")
        return ones

    ranked = sorted(arr, key=key)
    return ranked
