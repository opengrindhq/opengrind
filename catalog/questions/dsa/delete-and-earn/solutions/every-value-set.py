from collections import Counter


def delete_and_earn(nums: list[int]) -> int:
    counts = Counter(nums)
    values = sorted(counts)
    worth = {v: v * counts[v] for v in values}  # all copies of a kept value earn
    best = 0
    for mask in range(1 << len(values)):
        chosen = [values[i] for i in range(len(values)) if (mask >> i) & 1]
        total = sum(worth[v] for v in chosen)
        # Two chosen values one apart would delete each other.
        clash = any(b - a == 1 for a, b in zip(chosen, chosen[1:]))
        if clash:
            continue
        best = max(best, total)
    return best
