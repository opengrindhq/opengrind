def closest_word(query: str, words: list[str]) -> str:
    def edit_distance(a: str, b: str) -> int:
        prev = list(range(len(b) + 1))
        for i in range(1, len(a) + 1):
            cur = [i]
            for j in range(1, len(b) + 1):
                subst = prev[j - 1] + (a[i - 1] != b[j - 1])
                cur.append(min(prev[j] + 1, cur[j - 1] + 1, subst))
            prev = cur
        return prev[len(b)]

    best, best_d = None, -1
    for w in words:
        d = edit_distance(query, w)
        if best is None or d < best_d or (d == best_d and w < best):
            best, best_d = w, d
    return best
