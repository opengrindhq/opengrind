def xor_sum_of_and_pairs(arr1: list[int], arr2: list[int]) -> int:
    first = 0
    for value in arr1:
        first ^= value
    second = 0
    for value in arr2:
        second ^= value
    # Each pair's AND can be split across the XOR, so the pairs collapse into one AND of the two totals.
    return first & second
