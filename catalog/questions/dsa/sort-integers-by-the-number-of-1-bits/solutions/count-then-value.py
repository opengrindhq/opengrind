def sort_by_bits(arr: list[int]) -> list[int]:
    def key(x):
        ones = bin(x).count("1")
        return (ones, x)  # fewer 1 bits first; on a tie, the smaller value first

    ranked = sorted(arr, key=key)
    return ranked
