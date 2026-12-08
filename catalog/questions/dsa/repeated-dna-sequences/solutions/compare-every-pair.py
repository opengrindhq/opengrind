def find_repeated_dna_sequences(s: str) -> list[str]:
    windows = [s[i:i + 10] for i in range(len(s) - 9)]
    out = []
    for i in range(len(windows)):
        for j in range(i + 1, len(windows)):
            if windows[i] == windows[j] and windows[i] not in out:
                out.append(windows[i])
    return out
