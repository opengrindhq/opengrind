FREE = "free"  # a finger that is not on any key yet


def minimum_distance(word: str) -> int:
    def gap(a: str, b: str) -> int:
        if a == FREE:
            return 0  # the first key press costs nothing
        x, y = ord(a) - ord("A"), ord(b) - ord("A")
        return abs(x // 6 - y // 6) + abs(x % 6 - y % 6)

    def cheapest(i: int, last: str, other: str) -> int:
        # One finger rests on `last`, the letter just typed. The other finger rests on `other`.
        if i == len(word):
            return 0
        key = word[i]
        mover = last  # the finger that typed the letter before moves on
        move = gap(mover, key)
        keep = move + cheapest(i + 1, key, other)
        mover = other  # or the other finger moves, and `last` is where a finger stays behind
        move = gap(mover, key)
        swap = move + cheapest(i + 1, key, last)
        result = min(keep, swap)
        return result

    return cheapest(1, word[0], FREE)
