def most_common_frequency(nums: list[int]) -> int:
    freqs = [nums.count(v) for v in set(nums)]
    best_f, best_count = 0, 0
    for f in sorted(set(freqs)):
        c = freqs.count(f)
        if c > best_count:
            best_f, best_count = f, c
    return best_f
