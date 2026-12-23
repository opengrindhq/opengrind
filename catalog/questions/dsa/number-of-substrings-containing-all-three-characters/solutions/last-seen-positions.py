def number_of_substrings(s: str) -> int:
    last = {"a": -1, "b": -1, "c": -1}
    total = 0
    for i, ch in enumerate(s):
        last[ch] = i
        earliest = min(last.values())
        # Any start from 0 to earliest gives a substring ending at i that holds all three letters.
        if earliest >= 0:
            starts = earliest + 1
            total += starts
    return total
