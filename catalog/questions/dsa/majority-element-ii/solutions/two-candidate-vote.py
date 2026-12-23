def majority_element(nums: list[int]) -> list[int]:
    n = len(nums)
    first = second = None
    first_votes = second_votes = 0
    for value in nums:
        # Look for a match before filling an empty place, so no value takes both.
        if value == first:
            first_votes += 1
        elif value == second:
            second_votes += 1
        elif first_votes == 0:
            first, first_votes = value, 1
        elif second_votes == 0:
            second, second_votes = value, 1
        else:
            # Three different values leave together: this one and a copy of each candidate.
            first_votes -= 1
            second_votes -= 1
    result = []
    for candidate in (first, second):
        if candidate is None:
            continue
        count = nums.count(candidate)
        tripled = 3 * count
        if tripled > n:
            result.append(candidate)
    return result
