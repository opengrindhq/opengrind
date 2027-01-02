import sys


def minimum_white_tiles(floor: str, num_carpets: int, carpet_len: int) -> int:
    n = len(floor)
    # The recursion can be n calls deep; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), n + 100))
    white = [1 if tile == "1" else 0 for tile in floor]
    # bare[i]: white tiles among the first i tiles, with no carpet down.
    bare = [0] * (n + 1)
    for i in range(1, n + 1):
        bare[i] = bare[i - 1] + white[i - 1]

    def fewest(i, carpets):
        # Fewest visible white tiles among the first i tiles, with this many carpets for them.
        if carpets * carpet_len >= i:
            return 0  # enough carpet to cover them all
        if carpets == 0:
            return bare[i]
        tile = white[i - 1]
        cut = 1  # no carpet on the last tile
        leave = fewest(i - cut, carpets) + tile
        cut = carpet_len  # a carpet ends on the last tile
        cover = fewest(i - cut, carpets - 1)
        result = min(leave, cover)
        return result

    answer = fewest(n, num_carpets)
    return answer
