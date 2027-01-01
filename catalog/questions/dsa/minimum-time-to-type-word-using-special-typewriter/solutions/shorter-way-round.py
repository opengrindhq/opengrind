def min_time_to_type(word: str) -> int:
    total = 0
    pos = 0
    for ch in word:
        target = ord(ch) - ord("a")
        gap = abs(target - pos)
        other = 26 - gap
        moves = min(gap, other)
        total += moves + 1
        pos = target
    return total
