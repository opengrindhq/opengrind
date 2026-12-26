def find_the_longest_substring(s: str) -> int:
    bit_of = {"a": 1, "e": 2, "i": 4, "o": 8, "u": 16}
    first_seen = {0: 0}  # state -> the shortest prefix that has it; the empty prefix has state 0
    state = 0  # one bit per vowel: 1 when its count so far is odd
    best = 0
    for position, letter in enumerate(s, start=1):
        state ^= bit_of.get(letter, 0)  # a consonant changes nothing
        if state in first_seen:
            before = first_seen[state]
            length = position - before
            best = max(best, length)
        else:
            first_seen[state] = position  # only the first, never a later one
    return best
