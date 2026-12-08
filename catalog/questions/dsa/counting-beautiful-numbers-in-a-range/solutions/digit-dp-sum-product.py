def beautiful_numbers(l: int, r: int) -> int:
    def count_upto(x: int) -> int:
        digits = [int(c) for c in str(x)]
        # Numbers already below the bound, keyed by (digit sum, digit product). Sum 0 means no nonzero digit yet.
        free = {}
        ts, tp = 0, 1  # the bound's own prefix
        for bound in digits:
            nxt = {}
            for (s, p), c in free.items():
                for d in range(10):
                    key = (s + d, p * d) if s or d else (0, 1)
                    nxt[key] = nxt.get(key, 0) + c
            for d in range(bound):
                key = (ts + d, tp * d) if ts or d else (0, 1)
                nxt[key] = nxt.get(key, 0) + 1
            if ts or bound:
                ts, tp = ts + bound, tp * bound
            free = nxt
        total = 1 if ts > 0 and tp % ts == 0 else 0
        for (s, p), c in free.items():
            if s > 0 and p % s == 0:
                total += c
        return total

    return count_upto(r) - count_upto(l - 1)
