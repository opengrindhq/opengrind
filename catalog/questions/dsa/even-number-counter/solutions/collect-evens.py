def count_evens(nums: list[int]) -> int:
    evens = []
    for x in nums:
        if x % 2 == 0:
            evens.append(x)
    return len(evens)
