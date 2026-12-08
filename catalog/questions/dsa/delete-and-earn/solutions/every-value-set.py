from collections import Counter


def delete_and_earn(nums):
    counts = Counter(nums)
    values = sorted(counts)
    best = 0
    for mask in range(1 << len(values)):
        chosen = [values[i] for i in range(len(values)) if (mask >> i) & 1]
        # Two chosen values one apart would delete each other.
        if any(b - a == 1 for a, b in zip(chosen, chosen[1:])):
            continue
        best = max(best, sum(v * counts[v] for v in chosen))
    return best
