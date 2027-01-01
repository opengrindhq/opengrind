def min_time_to_type(word: str) -> int:
    total = 0
    pos = 0
    for ch in word:
        target = ord(ch) - ord("a")
        # Count one step at a time, each way round. A full turn is 26 steps.
        clockwise = 0
        while clockwise < 26 and (pos + clockwise) % 26 != target:
            clockwise += 1
        counter = 0
        while counter < 26 and (pos - counter + 26) % 26 != target:
            counter += 1
        moves = min(clockwise, counter)
        total += moves + 1
        pos = target
    return total
