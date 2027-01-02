from itertools import combinations


def min_operations(nums: list[int]) -> int:
    # Try every set of negative numbers to move, smallest sets first. moved holds their indices.
    negatives = [i for i in range(len(nums)) if nums[i] < 0]
    for size in range(len(negatives) + 1):
        for moved in combinations(negatives, size):
            sent = [nums[i] for i in moved]
            kept = [nums[i] for i in range(len(nums)) if i not in moved]
            order = kept + sent
            totals = []
            total = 0
            for x in order:
                total += x
                totals.append(total)
            if min(totals) >= 0:
                return size
    return len(negatives)
