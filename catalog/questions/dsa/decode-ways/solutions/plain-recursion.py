def num_decodings(s: str) -> int:
    n = len(s)

    def count_from(i: int) -> int:
        # The ways to cut the digits from position i to the end.
        if i == n:
            return 1  # nothing is left: the cut is finished, which is one way
        if s[i] == "0":
            return 0  # no piece starts with 0
        piece = s[i]  # the first piece: one digit
        rest = count_from(i + 1)
        total = rest
        if i + 1 < n and 10 <= int(s[i:i + 2]) <= 26:
            piece = s[i:i + 2]  # or two digits, a code from 10 to 26
            rest = count_from(i + 2)
            total += rest
        return total

    return count_from(0)
