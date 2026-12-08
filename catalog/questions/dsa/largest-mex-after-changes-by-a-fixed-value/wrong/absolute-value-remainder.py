def find_smallest_integer(nums: list[int], value: int) -> int:
    # Wrong on purpose: each element is grouped by the remainder of its absolute value.
    count = [0] * value
    for x in nums:
        count[abs(x) % value] += 1
    k = 0
    while count[k % value] > 0:
        count[k % value] -= 1
        k += 1
    return k
