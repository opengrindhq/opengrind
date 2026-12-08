def find_repeated_dna_sequences(s: str) -> list[str]:
    # Wrong on purpose: adds a window again each time it shows up after the first time.
    seen = set()
    out = []
    for i in range(len(s) - 9):
        w = s[i:i + 10]
        if w in seen:
            out.append(w)
        seen.add(w)
    return out
