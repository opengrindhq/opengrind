def merge_in_place(first: list[int], second: list[int]) -> None:
    # Wrong on purpose: swap only pairs that sit at the same index.
    for i in range(min(len(first), len(second))):
        if first[i] > second[i]:
            first[i], second[i] = second[i], first[i]
