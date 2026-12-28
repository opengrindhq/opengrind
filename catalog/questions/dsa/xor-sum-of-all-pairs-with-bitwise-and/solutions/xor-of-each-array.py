def xor_sum_of_and_pairs(arr1: list[int], arr2: list[int]) -> int:
    first = 0
    second = 0
    for a in arr1:
        first ^= a
    for b in arr2:
        second ^= b
    # A bit is left in a total when an odd number of its array has it. The answer needs both counts odd.
    answer = first & second
    return answer
