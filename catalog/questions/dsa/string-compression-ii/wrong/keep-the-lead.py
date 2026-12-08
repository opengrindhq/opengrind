def get_length_of_optimal_compression(s: str, k: int) -> int:
    # Wrong on purpose: a run always starts with the letter at its position; that letter is never deleted.
    n = len(s)
    INF = float("inf")

    def encoded(count: int) -> int:
        return 1 if count == 1 else 1 + len(str(count))

    best = [[0] * (k + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for left in range(k + 1):
            if n - i <= left:
                best[i][left] = 0
                continue
            result = INF
            same = diff = 0
            for j in range(i, n):
                if s[j] == s[i]:
                    same += 1
                else:
                    diff += 1
                    if diff > left:
                        break
                result = min(result, encoded(same) + best[j + 1][left - diff])
            best[i][left] = result
    return best[0][k]
