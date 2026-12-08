def num_different_integers(word: str) -> int:
    seen = set()
    i = 0
    n = len(word)
    while i < n:
        if "0" <= word[i] <= "9":
            j = i
            while j < n and "0" <= word[j] <= "9":
                j += 1
            # Keep one 0 when the run is all zeros, so "00" and "0" both become "0".
            seen.add(word[i:j].lstrip("0") or "0")
            i = j
        else:
            i += 1
    return len(seen)
