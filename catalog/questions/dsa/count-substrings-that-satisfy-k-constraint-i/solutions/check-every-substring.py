def count_k_constraint_substrings(s: str, k: int) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        zeros = ones = 0
        good = 0  # good substrings that begin at start
        for end in range(start, n):
            if s[end] == "0":
                zeros += 1
            else:
                ones += 1
            if zeros <= k or ones <= k:  # one limit is enough
                good += 1
        total += good
    return total
