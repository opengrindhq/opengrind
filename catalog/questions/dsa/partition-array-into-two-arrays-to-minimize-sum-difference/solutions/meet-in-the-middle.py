from bisect import bisect_left


def minimum_difference(nums):
    total = sum(nums)
    half = len(nums) // 2
    left = sums_by_size(nums[:half])
    right = sums_by_size(nums[half:])
    best = None
    for k in range(half + 1):
        partners = right[half - k]
        for a in left[k]:
            # With left sum a, the gap for a right sum b is |t - 2b|.
            t = total - 2 * a
            need = (t + 1) // 2  # half of t, rounded up
            # The first partner that is at least need, and the one just below it, are the only candidates.
            i = bisect_left(partners, need)
            gaps = [abs(t - 2 * partners[j]) for j in (i - 1, i) if 0 <= j < len(partners)]
            if best is None or min(gaps) < best:
                best = min(gaps)
    return best


def sums_by_size(part):
    # groups[c] holds the sums of every subset of part that uses exactly c numbers, sorted.
    m = len(part)
    groups = [[] for _ in range(m + 1)]
    for mask in range(1 << m):
        size, s = 0, 0
        for i in range(m):
            if mask >> i & 1:
                size += 1
                s += part[i]
        groups[size].append(s)
    for g in groups:
        g.sort()
    return groups
