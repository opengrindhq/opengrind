def count_zero_square_substrings(s: str) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        ones = 0
        for end in range(start, n):
            if s[end] == '1':
                ones += 1
            zeros = (end - start + 1) - ones
            needed = ones * ones
            if zeros == needed:
                total += 1
    return total
