def count_binary_substrings(s: str) -> int:
    # Wrong on purpose: every balanced substring counts, even when its digits are mixed.
    n = len(s)
    total = 0
    for i in range(n):
        zeros = ones = 0
        for j in range(i, n):
            if s[j] == "0":
                zeros += 1
            else:
                ones += 1
            if zeros == ones:
                total += 1
    return total
