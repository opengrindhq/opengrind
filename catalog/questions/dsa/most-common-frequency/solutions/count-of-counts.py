from collections import Counter


def most_common_frequency(nums: list[int]) -> int:
    counts = Counter(nums)
    by_count = Counter(counts.values())
    best_f, best_c = 0, 0
    for f in sorted(by_count):
        tally = by_count[f]  # how many values have the count f
        if tally > best_c:
            best_f, best_c = f, tally
    return best_f
