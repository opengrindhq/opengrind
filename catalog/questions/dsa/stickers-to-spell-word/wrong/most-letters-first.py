from collections import Counter


def min_stickers(stickers: list[str], target: str) -> int:
    # Wrong on purpose: each round takes the sticker that covers the most letters still needed.
    need = Counter(target)
    count = 0
    while sum(need.values()) > 0:
        best_gain, best = 0, None
        for word in stickers:
            counts = Counter(word)
            gain = sum(min(need[ch], counts[ch]) for ch in list(need))
            if gain > best_gain:
                best_gain, best = gain, counts
        if best is None:
            return -1
        for ch in list(need):
            need[ch] = max(0, need[ch] - best[ch])
        count += 1
    return count
