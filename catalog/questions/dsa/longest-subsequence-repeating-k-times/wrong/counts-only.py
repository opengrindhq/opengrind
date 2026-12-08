def longest_subsequence_repeated_k(s: str, k: int) -> str:
    # Wrong on purpose: it checks that each letter appears often enough, but never checks the order of the letters.
    available = {}
    for ch in s:
        available[ch] = available.get(ch, 0) + 1
    letters = sorted(ch for ch in available if available[ch] >= k)
    best = ""
    level = [""]
    while level:
        survivors = []
        for seq in level:
            for ch in letters:
                cand = seq + ch
                need = {}
                for x in cand:
                    need[x] = need.get(x, 0) + 1
                if all(need[x] * k <= available[x] for x in need):
                    survivors.append(cand)
        for cand in survivors:
            if len(cand) > len(best) or (len(cand) == len(best) and cand > best):
                best = cand
        level = survivors
    return best
