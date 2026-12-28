def all_unique_in_ranges(nums: list[int], queries: list[list[int]]) -> list[bool]:
    answers = []
    for l, r in queries:
        length = r - l + 1
        seen = set(nums[l:r + 1])  # a set keeps each value once
        answers.append(len(seen) == length)
    return answers
