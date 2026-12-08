def rearrange_characters(s: str, target: str) -> int:
    # Wrong on purpose: looks at each distinct letter of the target once, however many times it repeats.
    supply = [0] * 26
    for ch in s:
        supply[ord(ch) - ord("a")] += 1
    best = len(s)
    for ch in set(target):
        best = min(best, supply[ord(ch) - ord("a")])
    return best
