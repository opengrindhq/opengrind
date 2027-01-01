def count_vowel_substrings(word: str) -> int:
    total = 0
    run_start = 0
    last_seen = dict.fromkeys("aeiou", -1)
    for end, letter in enumerate(word):
        if letter not in "aeiou":
            # No substring can cross a consonant, so start again after it.
            run_start = end + 1
            last_seen = dict.fromkeys("aeiou", -1)
            continue
        last_seen[letter] = end
        earliest = min(last_seen.values())
        # Any start from run_start to earliest gives a substring ending at end that holds all five vowels.
        if earliest >= 0:
            starts = earliest - run_start + 1
            total += starts
    return total
