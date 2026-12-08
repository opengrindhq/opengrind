from collections import Counter


def min_window(s: str, t: str) -> str:
    best = None
    for i in range(len(s)):
        need = Counter(t)
        missing = len(t)
        for j in range(i, len(s)):
            if need[s[j]] > 0:
                missing -= 1
            need[s[j]] -= 1
            if missing == 0:
                # The first complete end is the shortest piece for this start.
                if best is None or j - i + 1 < len(best):
                    best = s[i:j + 1]
                break
    return "" if best is None else best
