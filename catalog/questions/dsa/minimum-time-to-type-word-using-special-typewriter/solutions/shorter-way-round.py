def min_time_to_type(word: str) -> int:
    total = 0
    pos = 0
    for ch in word:
        target = ord(ch) - ord("a")
        gap = abs(target - pos)
        total += min(gap, 26 - gap) + 1
        pos = target
    return total
