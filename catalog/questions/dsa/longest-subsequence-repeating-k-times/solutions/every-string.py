def longest_subsequence_repeated_k(s: str, k: int) -> str:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    # Only letters that appear at least k times can be part of an answer.
    letters = sorted(ch for ch in counts if counts[ch] >= k)

    best = ""
    level = [""]
    # An answer of this length uses length * k letters of s.
    for length in range(1, len(s) // k + 1):
        longer = []
        for seq in level:
            for ch in letters:
                cand = seq + ch
                longer.append(cand)
                fits = is_subsequence(cand * k, s)
                if fits and (len(cand) > len(best) or cand > best):
                    best = cand
        level = longer
    return best


def is_subsequence(wanted: str, s: str) -> bool:
    # Whether the letters of wanted are all in s, in order. Each one is looked for only after the one before it.
    unread = iter(s)
    return all(ch in unread for ch in wanted)
