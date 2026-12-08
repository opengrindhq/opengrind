def min_operations(nums: list[int], x: int, y: int) -> int:
    k = 0
    while True:
        picks = 0
        for v in nums:
            rem = v - k * y
            if rem > 0:
                picks += -(-rem // (x - y))
        if picks <= k:
            return k
        k += 1
