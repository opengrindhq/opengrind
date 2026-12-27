def closest_word(query: str, words: list[str]) -> str:
    # The fewest edits that turn a into b. Row i is for the first i letters of a, column j for the first j of b.
    def edit_distance(a: str, b: str) -> int:
        prev = list(range(len(b) + 1))  # an empty start of a: insert every letter
        for i, x in enumerate(a, 1):
            cur = [i]  # an empty start of b: delete every letter
            for j, y in enumerate(b, 1):
                corner = prev[j - 1]
                # Delete x (above), insert y (left), or replace x with y (corner), which is free when they match.
                fewest = min(prev[j] + 1, cur[j - 1] + 1, corner + (x != y))
                cur.append(fewest)
            prev = cur
        return prev[len(b)]

    best, best_dist = None, -1
    for w in words:
        dist = edit_distance(query, w)
        if best is None or dist < best_dist or (dist == best_dist and w < best):
            best, best_dist = w, dist
    return best
