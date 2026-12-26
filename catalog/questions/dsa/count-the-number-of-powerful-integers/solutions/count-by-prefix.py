def number_of_powerful_int(start, finish, limit, s):
    suffix = int(s)
    unit = 10 ** len(s)
    width = limit + 1

    def count_up_to(n):
        # Even the ending on its own is above n.
        if n < suffix:
            return 0
        # The largest leading part that keeps the number at most n.
        bound = (n - suffix) // unit
        digits = str(bound)
        total = 0
        for i, ch in enumerate(digits):
            d = int(ch)
            # A smaller allowed digit at this place leaves every later place free.
            smaller = min(width, d)
            free = width ** (len(digits) - i - 1)
            added = smaller * free
            total += added
            if d > limit:
                return total
        # Every digit of the bound is allowed, so the bound itself counts.
        total += 1
        return total

    high = count_up_to(finish)
    low = count_up_to(start - 1)
    answer = high - low
    return answer
