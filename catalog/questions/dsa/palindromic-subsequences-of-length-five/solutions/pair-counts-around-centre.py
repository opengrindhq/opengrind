MOD = 10**9 + 7


def count_palindromes(s: str) -> int:
    digits = [int(c) for c in s]
    n = len(digits)
    # before[k][a][b]: pairs of positions i < j < k with digits a then b.
    before = []
    single = [0] * 10
    pair = [[0] * 10 for _ in range(10)]
    for d in digits:
        before.append([row[:] for row in pair])
        for a in range(10):
            pair[a][d] += single[a]
        single[d] += 1
    # after[a][b] (kept while scanning from the right): pairs k < l < m with digits a then b.
    total = 0
    single_right = [0] * 10
    pair_right = [[0] * 10 for _ in range(10)]
    for k in range(n - 1, -1, -1):
        left = before[k]
        for a in range(10):
            for b in range(10):
                # outer digit a on the left, b inside; the right side reads b then a
                total = (total + left[a][b] * pair_right[b][a]) % MOD
        d = digits[k]
        for a in range(10):
            pair_right[d][a] += single_right[a]
        single_right[d] += 1
    return total
