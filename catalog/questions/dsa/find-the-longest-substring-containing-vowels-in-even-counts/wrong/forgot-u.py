def find_the_longest_substring(s: str) -> int:
    # Wrong on purpose: tracks only a, e, i and o, so the letter u never changes the state.
    bit_of = {"a": 1, "e": 2, "i": 4, "o": 8}
    first_seen = {0: 0}
    state = 0
    best = 0
    for position, letter in enumerate(s, start=1):
        state ^= bit_of.get(letter, 0)
        if state in first_seen:
            best = max(best, position - first_seen[state])
        else:
            first_seen[state] = position
    return best
