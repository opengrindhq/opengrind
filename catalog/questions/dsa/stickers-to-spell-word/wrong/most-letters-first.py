from collections import Counter


def min_stickers(stickers: list[str], target: str) -> int:
    # Wrong on purpose: each round takes the sticker that covers the most letters still needed.
    need = dict(Counter(target))
    count = 0
    while sum(need.values()) > 0:
        gain, picked = 0, None
        for sticker in stickers:
            have = Counter(sticker)
            covers = sum(min(need[ch], have[ch]) for ch in need)
            if covers > gain:
                gain, picked = covers, sticker
        if picked is None:
            return -1
        have = Counter(picked)
        for ch in need:
            need[ch] = max(0, need[ch] - have[ch])
        count += 1
    return count
