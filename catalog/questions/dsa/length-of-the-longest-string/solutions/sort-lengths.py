def max_length(strings: list[str]) -> int:
    lengths = []
    for s in strings:
        lengths.append(len(s))
    ordered = sorted(lengths)
    longest = ordered[-1]  # smallest first, so the largest length is last
    return longest
