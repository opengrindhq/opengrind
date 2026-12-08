def find_the_longest_substring(s: str) -> int:
    # Check every substring: start at each letter and extend to the right, tracking the vowel counts.
    bit_of = {"a": 1, "e": 2, "i": 4, "o": 8, "u": 16}
    best = 0
    for start in range(len(s)):
        state = 0
        for end in range(start, len(s)):
            state ^= bit_of.get(s[end], 0)
            if state == 0 and end - start + 1 > best:
                best = end - start + 1
    return best
