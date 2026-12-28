from array import array

MOD = 10**9 + 7


class Row(array):
    """A finished row of totals, 8 bytes each. Plain lists would take about three times the memory."""

    def __init__(self, kind, totals):
        self.longest = len(totals) - 1  # the most digits a last number has in this row


def number_of_combinations(num: str) -> int:
    n = len(num)
    # upto[end][length]: the splits of num[:end] whose last number has at most `length` digits.
    upto = [Row('q', [0])] + [None] * n
    for end in range(1, n + 1):
        row = [0] * (end + 1)
        total = 0
        for length in range(1, end + 1):
            start = end - length
            ways = 0
            if num[start] != '0':
                last = num[start:end]
                if start == 0:
                    ways = 1
                else:
                    prev = upto[start]
                    if length > start:
                        # Every number before this one is shorter, so every split of that text counts.
                        ways = prev[start]
                    else:
                        # Shorter numbers before it always count. The one of the same length counts if it is not larger.
                        shorter = prev[length - 1]
                        same = (prev[length] - shorter) % MOD
                        ways = shorter
                        if same:
                            before = num[start - length:start]
                            if before <= last:
                                ways += same
            total += ways
            row[length] = total % MOD
        upto[end] = Row('q', row)
    return upto[n][n]
