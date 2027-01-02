def find_smallest_integer(nums: list[int], value: int) -> int:
    count = [0] * value
    for x in nums:
        group = x % value
        count[group] += 1
    k = 0
    needed = 0
    while count[needed] > 0:
        count[needed] -= 1
        k += 1
        needed = k % value
    return k
