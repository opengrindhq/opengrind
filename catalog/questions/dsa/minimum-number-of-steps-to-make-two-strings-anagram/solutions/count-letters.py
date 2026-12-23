def min_steps(s: str, t: str) -> int:
    need = [0] * 26  # one count for each letter, a to z
    for letter in s:
        slot = ord(letter) - ord("a")
        need[slot] += 1  # s needs one more of this letter
    for letter in t:
        slot = ord(letter) - ord("a")
        need[slot] -= 1  # t brings one of this letter
    # A count above zero is how many of that letter t is short of.
    return sum(count for count in need if count > 0)
