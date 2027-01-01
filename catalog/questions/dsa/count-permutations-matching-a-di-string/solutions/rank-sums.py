MOD = 10**9 + 7


def count_di_permutations(s: str) -> int:
    n = len(s)
    # ways[i][j]: arrangements that fit the first i letters and whose last number has rank j.
    ways = [[0] * (n + 1) for _ in range(n + 1)]
    ways[0][0] = 1
    for i in range(n):
        letter = s[i]
        for j in range(i + 2):
            # The ranks the last number could have had before rank j was put after it.
            if letter == "I":
                low, high = 0, j - 1
            else:
                low, high = j, i
            total = 0
            for k in range(low, high + 1):
                total += ways[i][k]
            ways[i + 1][j] = total % MOD
    answer = sum(ways[n]) % MOD
    return answer
