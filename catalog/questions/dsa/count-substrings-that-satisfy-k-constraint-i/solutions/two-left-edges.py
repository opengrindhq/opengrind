def count_k_constraint_substrings(s: str, k: int) -> int:
    n = len(s)
    zeros = [0] * (n + 1)
    ones = [0] * (n + 1)
    for i, ch in enumerate(s):
        zeros[i + 1] = zeros[i] + (ch == "0")
        ones[i + 1] = ones[i] + (ch == "1")
    total = 0
    first_zero = 0  # furthest-left start with at most k zeros, for the current end
    first_one = 0  # furthest-left start with at most k ones, for the current end
    for end in range(n):
        while zeros[end + 1] - zeros[first_zero] > k:
            first_zero += 1
        while ones[end + 1] - ones[first_one] > k:
            first_one += 1
        start = min(first_zero, first_one)  # one limit is enough, so the smaller edge decides
        good = end - start + 1
        total += good
    return total
