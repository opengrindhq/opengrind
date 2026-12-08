def count_of_substrings(word: str, k: int) -> int:
    def at_least(need: int) -> int:
        # Substrings with all five vowels and at least `need` consonants.
        counts = {v: 0 for v in "aeiou"}
        missing = 5  # vowels with a zero count in the window
        consonants = 0
        left = 0
        total = 0
        for ch in word:
            if ch in counts:
                if counts[ch] == 0:
                    missing -= 1
                counts[ch] += 1
            else:
                consonants += 1
            # Move the left end while the window still qualifies.
            while missing == 0 and consonants >= need:
                gone = word[left]
                left += 1
                if gone in counts:
                    counts[gone] -= 1
                    if counts[gone] == 0:
                        missing += 1
                else:
                    consonants -= 1
            # Every start before `left` is valid for this right end.
            total += left
        return total

    return at_least(k) - at_least(k + 1)
