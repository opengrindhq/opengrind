def find_repeated_dna_sequences(s: str) -> list[str]:
    # Wrong on purpose: only looks at non-overlapping blocks of ten letters.
    seen = set()
    repeated = set()
    for i in range(0, len(s) - 9, 10):
        w = s[i:i + 10]
        if w in seen:
            repeated.add(w)
        seen.add(w)
    return list(repeated)
