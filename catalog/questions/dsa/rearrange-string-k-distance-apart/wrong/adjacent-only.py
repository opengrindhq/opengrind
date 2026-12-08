from collections import Counter


def rearrange_string(s: str, k: int) -> str:
    # Wrong on purpose: a letter only has to differ from the letter placed just before it, so k is ignored.
    if k <= 1:
        return s
    left = Counter(s)
    out = []
    prev = None
    for _ in range(len(s)):
        choices = [(-n, ch) for ch, n in left.items() if n > 0 and ch != prev]
        if not choices:
            return ""
        _, ch = min(choices)
        out.append(ch)
        left[ch] -= 1
        prev = ch
    return "".join(out)
