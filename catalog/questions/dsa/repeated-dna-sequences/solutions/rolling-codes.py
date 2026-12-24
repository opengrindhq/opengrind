def find_repeated_dna_sequences(s: str) -> list[str]:
    bits = {"A": 0, "C": 1, "G": 2, "T": 3}
    mask = (1 << 20) - 1  # ten letters, two bits each
    seen = set()
    repeated = {}
    code = 0
    for i, ch in enumerate(s):
        code = ((code << 2) | bits[ch]) & mask  # the mask drops the oldest letter
        if i >= 9:
            start = i - 9
            if code in seen and code not in repeated:
                repeated[code] = s[start:i + 1]
            seen.add(code)
    return list(repeated.values())
