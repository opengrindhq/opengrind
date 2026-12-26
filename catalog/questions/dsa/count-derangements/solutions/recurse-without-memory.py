import sys

MOD = 10**9 + 7


def count_derangements(n: int) -> int:
    sys.setrecursionlimit(10000)

    def derangements(k: int) -> int:
        if k == 0:
            return 1
        if k == 1:
            return 0
        # Take item k out and put the item in the last place back where k was. Either no item is in its
        # own place now, or only that one is, and the other k - 2 are not.
        one_smaller = derangements(k - 1)
        two_smaller = derangements(k - 2)
        places = k - 1  # item k can take any place but its own
        total = places * (one_smaller + two_smaller) % MOD
        return total

    return derangements(n)
