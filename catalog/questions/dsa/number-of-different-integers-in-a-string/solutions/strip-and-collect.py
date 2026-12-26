def num_different_integers(word: str) -> int:
    seen = set()
    i = 0
    n = len(word)
    while i < n:
        if "0" <= word[i] <= "9":
            j = i
            while j < n and "0" <= word[j] <= "9":
                j += 1
            digits = word[i:j]
            k = 0
            # Drop leading zeros, but never the last digit, so 00 becomes 0.
            while k < len(digits) - 1 and digits[k] == "0":
                k += 1
            stripped = digits[k:]
            seen.add(stripped)
            i = j
        else:
            i += 1
    return len(seen)
