def divide_array(nums: list[int]) -> bool:
    odd = set()
    for x in nums:
        if x in odd:
            odd.remove(x)
        else:
            odd.add(x)
    return not odd
