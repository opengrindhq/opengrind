from collections import Counter


def count_pairs(nums, low, high):
    def pairs_below(limit):
        # An XOR is below `limit` when, at the first digit where they differ, the limit has a 1 and the XOR a 0.
        # So for each 1 in the limit, count the XORs that match the limit before it and have a 0 there.
        total = 0
        for b in range(limit.bit_length() - 1, -1, -1):
            digit = (limit >> b) & 1
            if digit == 0:
                continue
            want = (limit >> b) ^ 1  # the first digits such an XOR has
            counts = Counter(v >> b for v in nums)  # how many numbers share each set of first digits
            if want == 0:
                found = sum(c * (c - 1) // 2 for c in counts.values())
            else:
                found = sum(c * counts.get(group ^ want, 0) for group, c in counts.items()) // 2
            total += found
        return total

    below_high = pairs_below(high + 1)
    below_low = pairs_below(low)
    return below_high - below_low
