from collections import Counter


def min_stickers(stickers: list[str], target: str) -> int:
    # Wrong on purpose: each round takes the first sticker in the list that helps at all.
    need = Counter(target)
    count = 0
    while sum(need.values()) > 0:
        pick = None
        for word in stickers:
            counts = Counter(word)
            if any(need[ch] > 0 and counts[ch] > 0 for ch in list(need)):
                pick = counts
                break
        if pick is None:
            return -1
        for ch in list(need):
            need[ch] = max(0, need[ch] - pick[ch])
        count += 1
    return count
