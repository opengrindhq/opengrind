from collections import Counter


def count_pairs(nums, low, high):
    def pairs_below(limit):
        # A pair's XOR is below `limit` when, at the first bit where the XOR and the limit differ, the limit has a 1.
        # For each set bit b of the limit, count the pairs that match the limit above b and have a 0 at b.
        total = 0
        for b in range(16):
            if not (limit >> b) & 1:
                continue
            want = (limit >> b) ^ 1
            counts = Counter(v >> b for v in nums)
            if want == 0:
                total += sum(c * (c - 1) // 2 for c in counts.values())
            else:
                ordered = sum(c * counts.get(v ^ want, 0) for v, c in counts.items())
                total += ordered // 2
        return total

    return pairs_below(high + 1) - pairs_below(low)
