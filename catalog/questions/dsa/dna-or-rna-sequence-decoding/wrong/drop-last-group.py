def decode_sequence(s: str) -> str:
    # Wrong on purpose: the loop stops one group early, so the last nucleotide is dropped.
    kind = "DNA" if s[:3] == "000" else "RNA"
    table = " ACGTU"
    decoded = "".join(table[int(s[i:i + 3], 2)] for i in range(3, len(s) - 3, 3))
    return f"{kind}: {decoded}"
