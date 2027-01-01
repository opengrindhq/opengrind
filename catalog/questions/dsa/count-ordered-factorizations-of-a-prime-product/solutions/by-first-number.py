from operator import le

MOD = 1000000007


def count_factorizations(nums: list[int]) -> int:
    # A divisor of X is one exponent per prime. Read them as digits, nums[0] first, and it gets a code.
    size = 1
    for a in nums:
        size *= a + 1

    def split(code: int) -> list[int]:
        exponents = []
        for a in nums:
            exponents.append(code % (a + 1))
            code //= a + 1
        return exponents

    divisors = [split(code) for code in range(size)]

    # count[code]: ordered sequences whose product is that divisor. The empty sequence makes 1.
    count = [0] * size
    count[0] = 1
    for code in range(1, size):
        have = divisors[code]
        total = 0
        # The first number takes something, so what is left is a smaller divisor of this one.
        for left in range(code):
            if all(map(le, divisors[left], have)):
                total += count[left]
        count[code] = total % MOD
    return count[size - 1]
