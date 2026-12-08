FREE = 26  # stands for a finger that has not been placed yet


def minimum_distance(word: str) -> int:
    letters = [ord(ch) - ord("A") for ch in word]
    gap = [[0] * 27 for _ in range(27)]
    for a in range(26):
        for b in range(26):
            gap[a][b] = abs(a // 6 - b // 6) + abs(a % 6 - b % 6)
    # best[last][other]: cheapest cost of the letters from position i on, when the finger that typed letter i - 1
    # rests on `last` and the other finger rests on `other`.
    best = [[0] * 27 for _ in range(27)]
    for i in range(len(letters) - 1, 0, -1):
        c = letters[i]
        best = [[min(gap[last][c] + best[c][other], gap[other][c] + best[c][last]) for other in range(27)]
                for last in range(27)]
    return best[letters[0]][FREE]
