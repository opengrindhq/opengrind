def number_of_substrings(s: str) -> int:
    last = {"a": -1, "b": -1, "c": -1}
    total = 0
    for i, ch in enumerate(s):
        last[ch] = i
        earliest = min(last.values())
        # Any start at or before the earliest of the three latest positions gives a valid substring ending here.
        if earliest >= 0:
            total += earliest + 1
    return total
