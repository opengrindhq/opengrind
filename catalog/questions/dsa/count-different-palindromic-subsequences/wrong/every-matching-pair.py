def count_palindromic_subsequences(s: str) -> int:
    # Wrong on purpose: wraps around every pair of equal letters, not only the outermost pair.
    MOD = 10**9 + 7
    memo = {}

    def count(i, j):
        if i > j:
            return 0
        if (i, j) in memo:
            return memo[(i, j)]
        total = 0
        for letter in "abcd":
            pos = [k for k in range(i, j + 1) if s[k] == letter]
            if not pos:
                continue
            total += 1
            for a in range(len(pos)):
                for b in range(a + 1, len(pos)):
                    total += 1 + count(pos[a] + 1, pos[b] - 1)
        total %= MOD
        memo[(i, j)] = total
        return total

    return count(0, len(s) - 1)
