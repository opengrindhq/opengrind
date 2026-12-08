def parity_labels_sorted(nums: list[int]) -> list[int]:
    labels = [0 if x % 2 == 0 else 1 for x in nums]
    return sorted(labels)
