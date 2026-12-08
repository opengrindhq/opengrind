def nearest_palindromic(n: str) -> str:
    # Wrong on purpose: when two palindromes are equally close, keeps the larger one.
    length = len(n)
    x = int(n)
    half = (length + 1) // 2
    candidates = {10 ** (length - 1) - 1, 10 ** length + 1}
    prefix = int(n[:half])
    for p in (prefix - 1, prefix, prefix + 1):
        s = str(p)
        if len(s) != half:
            continue
        rest = s[:-1] if length % 2 else s
        candidates.add(int(s + rest[::-1]))
    candidates.discard(x)
    return str(min(candidates, key=lambda c: (abs(c - x), -c)))
