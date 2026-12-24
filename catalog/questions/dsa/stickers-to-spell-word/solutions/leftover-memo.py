from collections import Counter


def min_stickers(stickers: list[str], target: str) -> int:
    counts = [Counter(sticker) for sticker in stickers]

    def cut(letters: str, have: Counter) -> str:
        # The letters still missing after one sticker, in sorted order. Subtracting stops at zero.
        return "".join(sorted((Counter(letters) - have).elements()))

    memo = {}  # letters missing -> fewest stickers, or -1 if they can't be covered

    def fewest(remaining: str) -> int:
        if remaining == "":
            return 0
        if remaining in memo:
            return memo[remaining]
        first = remaining[0]
        best = -1
        # Some sticker in any answer supplies the first missing letter, so only those need trying.
        for sticker, have in zip(stickers, counts):
            if have[first] == 0:
                continue
            rest = cut(remaining, have)
            after = fewest(rest)  # stickers still needed after this one
            if after != -1:
                count = after + 1
                if best == -1 or count < best:
                    best = count
        memo[remaining] = best
        return best

    result = fewest(target)
    return result
