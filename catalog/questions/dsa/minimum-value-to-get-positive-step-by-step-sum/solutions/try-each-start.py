def min_start_value(nums: list[int]) -> int:
    start = 1
    while True:
        total = start
        ok = True
        for value in nums:
            total += value
            if total < 1:
                ok = False
                break
        if ok:
            return start
        start += 1
