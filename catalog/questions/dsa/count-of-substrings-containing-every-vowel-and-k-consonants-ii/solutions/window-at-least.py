def count_of_substrings(word: str, k: int) -> int:
    def at_least(need: int) -> int:
        # Substrings with all five vowels and at least `need` consonants.
        counts = {v: 0 for v in "aeiou"}
        missing = 5  # how many of the five vowels the window lacks
        consonants = 0
        left = 0
        total = 0
        for right, ch in enumerate(word):
            if ch in counts:
                if counts[ch] == 0:
                    missing -= 1
                counts[ch] += 1
            else:
                consonants += 1
            # Move left on while the window still holds all we need.
            while missing == 0 and consonants >= need:
                gone = word[left]
                left += 1
                if gone in counts:
                    counts[gone] -= 1
                    if counts[gone] == 0:
                        missing += 1
                else:
                    consonants -= 1
            total += left  # every start before `left` works for this end
        return total

    at_least_k = at_least(k)
    more = at_least(k + 1)
    return at_least_k - more
