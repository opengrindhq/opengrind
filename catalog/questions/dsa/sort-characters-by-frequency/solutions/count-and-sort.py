from collections import Counter


def frequency_sort(s: str) -> str:
    counts = Counter(s)
    # Most copies first; each character is written out as one block.
    return "".join(ch * k for ch, k in sorted(counts.items(), key=lambda item: -item[1]))
