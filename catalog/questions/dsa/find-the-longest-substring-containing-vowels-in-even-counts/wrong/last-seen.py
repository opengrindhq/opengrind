def find_the_longest_substring(s: str) -> int:
    # Wrong on purpose: remembers only the latest position of each state, so stretches are cut short.
    bit_of = {"a": 1, "e": 2, "i": 4, "o": 8, "u": 16}
    last_seen = {0: 0}
    state = 0
    best = 0
    for position, letter in enumerate(s, start=1):
        state ^= bit_of.get(letter, 0)
        if state in last_seen:
            best = max(best, position - last_seen[state])
        last_seen[state] = position
    return best
