def three_equal_parts(arr: list[int]) -> list[int]:
    n = len(arr)
    ones = [i for i, bit in enumerate(arr) if bit == 1]
    if not ones:
        return [0, 2]
    if len(ones) % 3 != 0:
        return [-1, -1]
    # Each part holds the same number of ones, so the cut points follow from where the ones are.
    t = len(ones) // 3
    p1, p2, p3 = ones[0], ones[t], ones[2 * t]
    # The last part, from its first 1 to the end, is the pattern. The first two parts must read the same
    # pattern from their own first 1; zeros in front of a part don't change its value.
    length = n - p3
    target = arr[p3:]
    if arr[p1:p1 + length] == target and arr[p2:p2 + length] == target:
        return [p1 + length - 1, p2 + length]
    return [-1, -1]
