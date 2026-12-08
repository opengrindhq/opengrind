def maximum_value_sum(board):
    m, n = len(board), len(board[0])
    # A rook outside the three biggest cells of its row can always move to one of those cells, so only they are candidates.
    cands = []
    for r in range(m):
        row = board[r]
        for c in sorted(range(n), key=lambda c: row[c], reverse=True)[:3]:
            cands.append((row[c], r, c))
    cands.sort(reverse=True)
    L = len(cands)
    best = None
    for i in range(L):
        vi, ri, ci = cands[i]
        if best is not None and 3 * vi <= best:
            break
        for j in range(i + 1, L):
            vj, rj, cj = cands[j]
            if best is not None and vi + 2 * vj <= best:
                break
            if rj == ri or cj == ci:
                continue
            # Candidates are sorted by value, so the first valid third one is the best for this pair.
            for k in range(j + 1, L):
                vk, rk, ck = cands[k]
                if rk == ri or rk == rj or ck == ci or ck == cj:
                    continue
                total = vi + vj + vk
                if best is None or total > best:
                    best = total
                break
    return best
