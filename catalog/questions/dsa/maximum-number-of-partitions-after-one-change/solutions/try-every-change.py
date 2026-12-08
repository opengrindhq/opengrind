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
    best = count_pieces(s, k)
    for p in range(len(s)):
        for c in "abcdefghijklmnopqrstuvwxyz":
            if c != s[p]:
                best = max(best, count_pieces(s[:p] + c + s[p + 1:], k))
    return best
