def number_of_powerful_int(start, finish, limit, s):
    suffix = int(s)
    unit = 10 ** len(s)
    width = limit + 1

    def count_prefixes(bound):
        # Leading parts from 0 to bound whose every digit is at most limit.
        digits = str(bound)
        total = 0
        for i, ch in enumerate(digits):
            d = int(ch)
            total += min(width, d) * width ** (len(digits) - i - 1)
            if d > limit:
                return total
        return total + 1

    def count_up_to(n):
        if n < suffix:
            return 0
        return count_prefixes((n - suffix) // unit)

    return count_up_to(finish) - count_up_to(start - 1)
