def count_vowel_substrings(word: str) -> int:
    total = 0
    run_start = 0
    last_seen = {}
    for end, letter in enumerate(word):
        if letter not in "aeiou":
            run_start = end + 1
            last_seen = {}
            continue
        last_seen[letter] = end
        if len(last_seen) == 5:
            # Every start up to the earliest last-seen vowel still covers all five vowels.
            total += min(last_seen.values()) - run_start + 1
    return total
