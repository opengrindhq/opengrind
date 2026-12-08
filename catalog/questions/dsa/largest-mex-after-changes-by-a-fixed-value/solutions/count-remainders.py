def find_smallest_integer(nums: list[int], value: int) -> int:
    count = [0] * value
    for x in nums:
        count[x % value] += 1
    k = 0
    while count[k % value] > 0:
        count[k % value] -= 1
        k += 1
    return k
