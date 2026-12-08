FREE = 26  # stands for a finger that has not been placed yet


def minimum_distance(word: str) -> int:
    letters = [ord(ch) - ord("A") for ch in word]

    def gap(a: int, b: int) -> int:
        if a == FREE:
            return 0
        return abs(a // 6 - b // 6) + abs(a % 6 - b % 6)

    def cheapest(i: int, last: int, other: int) -> int:
        # `last` is where the finger that typed letter i - 1 rests; `other` is where the other finger rests.
        if i == len(letters):
            return 0
        c = letters[i]
        return min(gap(last, c) + cheapest(i + 1, c, other), gap(other, c) + cheapest(i + 1, c, last))

    return cheapest(1, letters[0], FREE)
