def count_pieces(s: str, k: int) -> int:
    pieces, i = 0, 0
    while i < len(s):
        pieces += 1
        seen = set()
        while i < len(s) and (s[i] in seen or len(seen) < k):
            seen.add(s[i])
            i += 1
    return pieces


def max_partitions_after_operations(s: str, k: int) -> int:
    # Wrong on purpose: only the letter that opens a piece of the unchanged string gets changed.
    best = count_pieces(s, k)
    i = 0
    while i < len(s):
        start = i
        seen = set()
        while i < len(s) and (s[i] in seen or len(seen) < k):
            seen.add(s[i])
            i += 1
        for c in "abcdefghijklmnopqrstuvwxyz":
            if c != s[start]:
                best = max(best, count_pieces(s[:start] + c + s[start + 1:], k))
    return best
