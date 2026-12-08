from array import array

MOD = 10**9 + 7


def number_of_combinations(num: str) -> int:
    n = len(num)
    # upto[end][length]: the splits of num[:end] whose last number has at most `length` digits.
    upto = [array('q', [0])] + [None] * n
    for end in range(1, n + 1):
        row = [0] * (end + 1)
        total = 0
        for length in range(1, end + 1):
            start = end - length
            ways = 0
            if num[start] != '0':
                if start == 0:
                    ways = 1
                else:
                    prev = upto[start]
                    if length > start:
                        # Every split before this point ends with a shorter number, so all of them count.
                        ways = prev[start]
                    else:
                        # Shorter previous numbers always count. Same-length ones count if they are not larger.
                        ways = prev[length - 1]
                        same = (prev[length] - ways) % MOD
                        if same and num[start - length:start] <= num[start:end]:
                            ways += same
            total += ways
            row[length] = total % MOD
        upto[end] = array('q', row)
    return upto[n][n]
