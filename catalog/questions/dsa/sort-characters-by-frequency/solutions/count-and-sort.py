def frequency_sort(s: str) -> str:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    # Most copies first; each character is written out as one block.
    blocks = sorted(counts.items(), key=lambda block: -block[1])
    out = []
    for ch, copies in blocks:
        out.append(ch * copies)
    return "".join(out)
