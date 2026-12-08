from collections import Counter
from functools import lru_cache


def min_stickers(stickers: list[str], target: str) -> int:
    sticker_counts = [Counter(word) for word in stickers]

    def leftover(remaining: str, used: Counter) -> str:
        need = Counter(remaining)
        for ch, k in used.items():
            need[ch] -= k
        return "".join(ch * k for ch, k in sorted(need.items()) if k > 0)

    @lru_cache(maxsize=None)
    def fewest(remaining: str) -> int:
        if remaining == "":
            return 0
        best = -1
        # Some sticker in any answer supplies the first missing letter, so only those need trying.
        for counts in sticker_counts:
            if counts[remaining[0]] == 0:
                continue
            rest = fewest(leftover(remaining, counts))
            if rest != -1 and (best == -1 or rest + 1 < best):
                best = rest + 1
        return best

    return fewest(target)
