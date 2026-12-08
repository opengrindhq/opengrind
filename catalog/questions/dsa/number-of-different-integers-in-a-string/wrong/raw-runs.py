def num_different_integers(word: str) -> int:
    # Wrong on purpose: compares the digit runs exactly as written, leading zeros included.
    seen = set()
    i = 0
    n = len(word)
    while i < n:
        if "0" <= word[i] <= "9":
            j = i
            while j < n and "0" <= word[j] <= "9":
                j += 1
            seen.add(word[i:j])
            i = j
        else:
            i += 1
    return len(seen)
