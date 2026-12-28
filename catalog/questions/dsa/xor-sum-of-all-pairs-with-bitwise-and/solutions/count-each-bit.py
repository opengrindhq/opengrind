def xor_sum_of_and_pairs(arr1: list[int], arr2: list[int]) -> int:
    highest = max(max(arr1), max(arr2))
    result = 0
    for bit in range(highest.bit_length()):
        place = 1 << bit
        ones1 = sum(a >> bit & 1 for a in arr1)
        ones2 = sum(b >> bit & 1 for b in arr2)
        # A pair keeps this bit only when both of its numbers have it.
        pairs = ones1 * ones2
        if pairs % 2 == 1:
            result += place
    return result
