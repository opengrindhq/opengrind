def find_the_longest_substring(s: str) -> int:
    bit_of = {"a": 1, "e": 2, "i": 4, "o": 8, "u": 16}
    best = 0
    for start in range(len(s)):
        state = 0  # one bit per vowel: 1 when its count in this substring is odd
        for end in range(start, len(s)):
            state ^= bit_of.get(s[end], 0)  # a consonant changes nothing
            length = end - start + 1
            if state == 0:
                best = max(best, length)
    return best
