def number_of_substrings(s: str) -> int:
    # Wrong on purpose: the ones must be more than the square of the zeros, so an exact match is dropped.
    n = len(s)
    total = 0
    for i in range(n):
        zeros = 0
        ones = 0
        for j in range(i, n):
            if s[j] == "0":
                zeros += 1
            else:
                ones += 1
            if ones > zeros * zeros:
                total += 1
    return total
