def number_of_substrings(s: str) -> int:
    last = {"a": -1, "b": -1, "c": -1}
    total = 0
    for i, ch in enumerate(s):
        last[ch] = i
        if min(last.values()) >= 0:
            total += max(last.values()) + 1
    return total
