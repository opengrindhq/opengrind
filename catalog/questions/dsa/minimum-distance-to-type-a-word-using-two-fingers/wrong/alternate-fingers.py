def minimum_distance(word: str) -> int:
    # Wrong on purpose: the two fingers take turns, so each letter is typed by the finger that typed the letter two places before it.
    total = 0
    for i in range(2, len(word)):
        a, b = ord(word[i - 2]) - ord("A"), ord(word[i]) - ord("A")
        total += abs(a // 6 - b // 6) + abs(a % 6 - b % 6)
    return total
