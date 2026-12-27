FREE = 26  # a finger that is not on any key yet


def minimum_distance(word: str) -> int:
    letters = [ord(ch) - ord("A") for ch in word]
    # gap[a][b]: how far a finger on key a moves to reach key b. A free finger pays nothing for its first press.
    gap = [[0 if FREE in (a, b) else abs(a // 6 - b // 6) + abs(a % 6 - b % 6) for b in range(27)] for a in range(27)]
    # best[last][other]: cheapest cost of the letters from position i on, when the finger that typed letter i - 1
    # rests on `last` and the other finger rests on `other`.
    best = [[0] * 27] * 27  # after the last letter nothing is left to pay; no row is ever changed in place
    for i in range(len(letters) - 1, 0, -1):
        c = letters[i]
        best = [[min(gap[last][c] + best[c][other], gap[other][c] + best[c][last]) for other in range(27)]
                for last in range(27)]
    return best[letters[0]][FREE]
