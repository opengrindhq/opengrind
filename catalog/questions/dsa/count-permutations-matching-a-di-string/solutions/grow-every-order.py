MOD = 10**9 + 7


def count_di_permutations(s: str) -> int:
    n = len(s)

    def grow(order: list[int]) -> int:
        # How many full permutations grow out of this arrangement of the numbers 0 to placed - 1.
        placed = len(order)
        if placed == n + 1:
            return 1
        last = order[-1]
        letter = s[placed - 1]
        if letter == "I":
            # A rise: the new number ranks above the last one.
            low, high = last + 1, placed
        else:
            # A fall: the new number takes the last one's rank or lower.
            low, high = 0, last
        total = 0
        for rank in range(low, high + 1):
            # Make room: every number at this rank or higher moves up by one.
            grown = [v + 1 if v >= rank else v for v in order] + [rank]
            found = grow(grown)
            so_far = total + found
            total = so_far
        return total % MOD

    answer = grow([0])
    return answer
