MOD = 10**9 + 7


def count_palindromes(s: str) -> int:
    n = len(s)
    # before[k][a][b]: pairs of positions i < j < k holding digit a, then digit b.
    before = []
    single = [0] * 10
    pair = [[0] * 10 for _ in range(10)]
    for i in range(n):
        d = int(s[i])
        before.append([row[:] for row in pair])
        for a in range(10):
            # Every earlier a makes one new pair with this d.
            pair[a][d] += single[a]
        single[d] += 1
    total = 0
    single_right = [0] * 10
    # pair_right[b][a]: pairs of positions after the middle k holding digit b, then digit a.
    pair_right = [[0] * 10 for _ in range(10)]
    for k in range(n - 1, -1, -1):
        left = before[k]
        # The left side reads a then b, so the right side must read b then a.
        made = [[left[a][b] * pair_right[b][a] for b in range(10)] for a in range(10)]
        here = sum(map(sum, made))
        total = (total + here) % MOD
        # The middle moves left, so its digit c now stands before every digit on the right.
        c = int(s[k])
        for a in range(10):
            pair_right[c][a] += single_right[a]
        single_right[c] += 1
    return total
