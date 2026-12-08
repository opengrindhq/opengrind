def longest_subsequence_repeated_k(s: str, k: int) -> str:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    # Only letters that appear at least k times can be part of an answer.
    letters = sorted(ch for ch in counts if counts[ch] >= k)

    def repeats(seq: str) -> bool:
        # Match seq k times in a row against s, always taking the earliest next match.
        pos = 0
        for _ in range(k):
            for ch in seq:
                pos = s.find(ch, pos)
                if pos < 0:
                    return False
                pos += 1
        return True

    best = ""
    level = [""]
    while level:
        # A string that repeats k times has a prefix that does too, so only survivors get extended.
        survivors = []
        for seq in level:
            for ch in letters:
                cand = seq + ch
                if repeats(cand):
                    survivors.append(cand)
        for cand in survivors:
            if len(cand) > len(best) or (len(cand) == len(best) and cand > best):
                best = cand
        level = survivors
    return best
