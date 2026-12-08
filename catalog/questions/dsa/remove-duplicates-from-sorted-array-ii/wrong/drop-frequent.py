def remove_duplicates(nums: list[int]) -> list[int]:
    # Wrong on purpose: drops every copy of any value that appears more than twice in the whole list.
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    return [x for x in nums if counts[x] <= 2]
