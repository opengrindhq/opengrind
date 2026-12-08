def count_palindromes(s: str) -> int:
    # Wrong on purpose: the same counting, but the total is never reduced modulo 10^9 + 7.
    digits = [int(c) for c in s]
    n = len(digits)
    before = []
    single = [0] * 10
    pair = [[0] * 10 for _ in range(10)]
    for d in digits:
        before.append([row[:] for row in pair])
        for a in range(10):
            pair[a][d] += single[a]
        single[d] += 1
    total = 0
    single_right = [0] * 10
    pair_right = [[0] * 10 for _ in range(10)]
    for k in range(n - 1, -1, -1):
        left = before[k]
        for a in range(10):
            for b in range(10):
                total += left[a][b] * pair_right[b][a]
        d = digits[k]
        for a in range(10):
            pair_right[d][a] += single_right[a]
        single_right[d] += 1
    return total
