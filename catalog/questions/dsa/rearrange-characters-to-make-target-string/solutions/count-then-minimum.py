def rearrange_characters(s: str, target: str) -> int:
    supply = [0] * 26
    need = [0] * 26
    for ch in s:
        supply[ord(ch) - ord("a")] += 1
    for ch in target:
        need[ord(ch) - ord("a")] += 1
    best = len(s)
    for i in range(26):
        if need[i]:
            best = min(best, supply[i] // need[i])
    return best
