def num_different_integers(word: str) -> int:
    # Wrong on purpose: counts every run of digits, without merging the ones that repeat.
    count = 0
    i = 0
    n = len(word)
    while i < n:
        if "0" <= word[i] <= "9":
            j = i
            while j < n and "0" <= word[j] <= "9":
                j += 1
            count += 1
            i = j
        else:
            i += 1
    return count
