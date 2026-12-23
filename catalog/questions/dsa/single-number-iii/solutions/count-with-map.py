def single_number(nums: list[int]) -> list[int]:
    counts = {}
    for value in nums:
        copies = counts.get(value, 0) + 1
        counts[value] = copies
    out = []
    for value, count in counts.items():
        if count == 1:
            out.append(value)
    return out
