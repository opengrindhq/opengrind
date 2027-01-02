def beautiful_numbers(l: int, r: int) -> int:
    def count_upto(x: int) -> int:
        digits = [int(c) for c in str(x)]
        # How many starts are already below x, for each (digit sum, digit product). Sum 0 means no nonzero digit yet.
        below = {}
        own_sum, own_product = 0, 1  # the digits of x itself so far
        for bound in digits:
            # A start below x can take any next digit. The digits of x itself drop below x only with a smaller one.
            starts = [(s, p, n, 10) for (s, p), n in below.items()] + [(own_sum, own_product, 1, bound)]
            below = {}
            for s, p, n, top in starts:
                for d in range(top):
                    key = (s + d, p * d) if s or d else (0, 1)
                    below[key] = below.get(key, 0) + n
            if own_sum or bound:
                own_sum, own_product = own_sum + bound, own_product * bound
        total = 1 if own_sum > 0 and own_product % own_sum == 0 else 0
        for (s, p), n in below.items():
            if s > 0 and p % s == 0:
                total += n
        return total

    up_to_r = count_upto(r)
    below_l = count_upto(l - 1)
    return up_to_r - below_l
