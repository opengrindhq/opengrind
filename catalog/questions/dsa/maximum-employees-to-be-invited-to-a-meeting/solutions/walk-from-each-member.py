def maximum_invitations(favorite):
    n = len(favorite)
    # longest[v] is the longest line that ends at v and counts v itself. It stays 0 unless v is in a pair.
    longest = [0] * n
    best_ring = 0
    for start in range(n):
        cur = start
        seen = {start}
        while favorite[favorite[cur]] != cur and favorite[cur] not in seen:
            cur = favorite[cur]
            seen.add(cur)
        length = len(seen)
        if favorite[favorite[cur]] == cur:
            longest[cur] = max(longest[cur], length)
        elif favorite[cur] == start:
            best_ring = max(best_ring, length)
    pair_total = sum(longest)
    return max(best_ring, pair_total)
