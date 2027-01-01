def is_prime(x: int) -> bool:
    if x < 2:
        return False
    if x % 2 == 0:
        return x == 2
    d = 3
    while d * d <= x:
        if x % d == 0:
            return False
        d += 2
    return True


def count_prime_splits(s: str) -> int:
    n = len(s)

    def count_from(i: int) -> int:
        # The ways to cut the digits from position i to the end.
        if i == n:
            return 1  # nothing is left: the cut is finished, which is one way
        if s[i] == '0':
            return 0  # no piece starts with 0
        total = 0
        for end in range(i + 1, n + 1):
            piece = s[i:end]  # a first piece to try
            if is_prime(int(piece)):
                found = count_from(end)  # the ways to cut what is left
                before = total  # the ways that start with a shorter piece
                total = before + found
        return total

    return count_from(0)
