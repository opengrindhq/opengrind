from collections import Counter


def rearrange_string(s: str, k: int) -> str:
    # Wrong on purpose: takes the first allowed letter in the alphabet and never looks at how many copies are left.
    left = Counter(s)
    last = {}
    out = []
    for place in range(len(s)):
        allowed = [c for c in sorted(left) if left[c] > 0 and (c not in last or place - last[c] >= k)]
        if not allowed:
            return ""
        ch = allowed[0]
        out.append(ch)
        left[ch] -= 1
        last[ch] = place
    return "".join(out)
