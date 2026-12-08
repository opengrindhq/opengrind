def frequency_sort(s: str) -> str:
    # Wrong on purpose: writes the blocks in the order each character first appears, without sorting by count.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    return "".join(ch * k for ch, k in counts.items())
