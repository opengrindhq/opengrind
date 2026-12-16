from collections import Counter


def min_window(s: str, t: str) -> str:
    best_start, best_len = 0, None
    for start in range(len(s)):
        need = Counter(t)  # above zero: copies this piece still lacks
        missing = len(t)
        for end in range(start, len(s)):
            ch = s[end]
            if need[ch] > 0:
                missing -= 1
            need[ch] -= 1
            if missing == 0:
                # The first complete end is the shortest piece for this start.
                length = end - start + 1
                if best_len is None or length < best_len:
                    best_start, best_len = start, length
                break
    return "" if best_len is None else s[best_start:best_start + best_len]
