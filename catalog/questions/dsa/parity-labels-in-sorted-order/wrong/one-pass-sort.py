def parity_labels_sorted(nums: list[int]) -> list[int]:
    # Wrong on purpose: one bubble-sort pass over the labels leaves 1s ahead of 0s.
    labels = [0 if x % 2 == 0 else 1 for x in nums]
    for i in range(len(labels) - 1):
        if labels[i] > labels[i + 1]:
            labels[i], labels[i + 1] = labels[i + 1], labels[i]
    return labels
