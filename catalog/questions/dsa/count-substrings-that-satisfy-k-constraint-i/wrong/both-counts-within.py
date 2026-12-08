def count_k_constraint_substrings(s: str, k: int) -> int:
    # Wrong on purpose: requires both the zeros and the ones to be at most k, when one of them is enough.
    n = len(s)
    total = 0
    for start in range(n):
        zeros = ones = 0
        for end in range(start, n):
            if s[end] == "0":
                zeros += 1
            else:
                ones += 1
            if zeros <= k and ones <= k:
                total += 1
    return total
