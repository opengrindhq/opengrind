def three_equal_parts(arr: list[int]) -> list[int]:
    n = len(arr)
    ones = []
    for pos in range(n):
        if arr[pos] == 1:
            ones.append(pos)
    if not ones:
        return [0, 2]
    if len(ones) % 3 != 0:
        return [-1, -1]
    # Equal numbers hold the same number of ones, so we know which ones each part gets.
    share = len(ones) // 3
    p1, p2, p3 = ones[0], ones[share], ones[2 * share]
    # The last part must run to the end of the list. From its first 1, it is the pattern the others must match.
    length = n - p3
    for k in range(length):
        first_bit, second_bit, last_bit = arr[p1 + k], arr[p2 + k], arr[p3 + k]
        if first_bit != last_bit or second_bit != last_bit:
            return [-1, -1]
    # Cut right after each copy. The zeros that follow go in front of the next part, where they change nothing.
    i = p1 + length - 1
    j = p2 + length
    return [i, j]
