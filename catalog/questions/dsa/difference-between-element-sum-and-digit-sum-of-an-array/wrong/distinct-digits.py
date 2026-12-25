def difference_of_sum(nums: list[int]) -> int:
    elem_sum = sum(nums)
    digit_sum = 0
    for x in nums:
        seen = set()
        for ch in str(x):
            if ch not in seen:
                seen.add(ch)
                digit_sum += int(ch)
    return abs(elem_sum - digit_sum)
