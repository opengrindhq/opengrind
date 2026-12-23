def pivot_array(nums: list[int], pivot: int) -> list[int]:
    smaller, equal, larger = [], [], []
    for x in nums:
        if x < pivot:
            smaller.append(x)
        elif x == pivot:
            equal.append(x)
        else:
            larger.append(x)
    result = smaller + equal + larger
    return result
