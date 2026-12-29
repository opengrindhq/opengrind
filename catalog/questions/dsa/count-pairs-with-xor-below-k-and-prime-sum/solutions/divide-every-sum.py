def count_pairs(nums: list[int], k: int) -> int:
    count = 0
    n = len(nums)
    for i in range(n - 1):
        for j in range(i + 1, n):
            xor_value = nums[i] ^ nums[j]
            total = nums[i] + nums[j]
            divisor = 0
            if xor_value < k:
                d = 2
                while d * d <= total:
                    if total % d == 0:
                        divisor = d
                        break
                    d += 1
                if total >= 2 and divisor == 0:
                    count += 1
    return count
