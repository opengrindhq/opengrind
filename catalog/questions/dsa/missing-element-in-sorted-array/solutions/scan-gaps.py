def missing_element(nums: list[int], k: int) -> int:
    # k is how many missing numbers are still to go. Each gap that is too small uses up some of them.
    for i in range(1, len(nums)):
        before = nums[i - 1]
        gap = nums[i] - before - 1
        if k <= gap:
            answer = before + k
            return answer
        k -= gap
    # Past the last value every number is missing.
    answer = nums[-1] + k
    return answer
