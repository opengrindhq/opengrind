def get_length_of_optimal_compression(s: str, k: int) -> int:
    n = len(s)
    INF = float("inf")

    def encoded(count: int) -> int:
        # A single letter is written alone; a longer run adds its count in decimal.
        return 1 if count == 1 else 1 + len(str(count))

    # best[i][left]: shortest encoding of s[i:] when at most `left` more letters may be deleted.
    best = [[0] * (k + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for left in range(k + 1):
            drop = best[i + 1][left - 1] if left > 0 else INF
            keep = INF
            if n - i <= left:
                best[i][left] = 0
                continue
            same = diff = 0
            for j in range(i, n):
                if s[j] == s[i]:
                    same += 1
                else:
                    diff += 1
                    if diff > left:
                        break
                run_cost = encoded(same)
                rest = best[j + 1][left - diff]
                # On a tie, take the longer run. The rest starts at `after` with `spare` deletions left.
                if run_cost + rest <= keep:
                    keep = run_cost + rest
                    after, spare = j + 1, left - diff
            best[i][left] = min(drop, keep)
    return best[0][k]
