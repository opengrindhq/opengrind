def min_element(nums: list[int]) -> int:
    def digit_sum(n: int) -> int:
        total = 0
        while n:
            total += n % 10
            n //= 10
        return total

    return min(digit_sum(n) for n in nums)
