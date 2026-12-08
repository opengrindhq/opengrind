def majority_element(nums: list[int]) -> list[int]:
    first, second = None, None
    first_votes = second_votes = 0
    for v in nums:
        if v == first:
            first_votes += 1
        elif v == second:
            second_votes += 1
        elif first_votes == 0:
            first, first_votes = v, 1
        elif second_votes == 0:
            second, second_votes = v, 1
        else:
            first_votes -= 1
            second_votes -= 1
    return [c for c in (first, second) if c is not None and 3 * nums.count(c) > len(nums)]
