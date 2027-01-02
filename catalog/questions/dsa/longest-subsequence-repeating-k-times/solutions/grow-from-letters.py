def longest_subsequence_repeated_k(s: str, k: int) -> str:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    # Only letters that appear at least k times can be part of an answer.
    letters = sorted(ch for ch in counts if counts[ch] >= k)

    best = ""
    level = [""]
    while level:
        # A string that repeats k times has a prefix that does too, so only survivors get extended.
        survivors = []
        for seq in level:
            for ch in letters:
                cand = seq + ch
                wanted = cand * k
                spots = earliest_spots(s, wanted)
                fits = len(spots) == len(wanted)
                if fits:
                    survivors.append(cand)
        for kept in survivors:
            if len(kept) > len(best) or (len(kept) == len(best) and kept > best):
                best = kept
        level = survivors
    return best


def earliest_spots(s: str, wanted: str) -> list[int]:
    # Where each letter of wanted is found in s, always the earliest one left. Stops at the first letter not found.
    spots = []
    spot = -1
    for ch in wanted:
        spot = s.find(ch, spot + 1)
        if spot < 0:
            break
        spots.append(spot)
    return spots
