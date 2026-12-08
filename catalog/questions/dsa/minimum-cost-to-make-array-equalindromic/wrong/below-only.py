LIMIT = 10**9


def palindromes_near(x: int) -> list[int]:
    length = len(str(x))
    odd = length % 2 == 1
    half = int(str(x)[: (length + 1) // 2])
    found = {10 ** (length - 1) - 1, 10 ** length - 1, 10 ** length + 1}
    for h in (half - 1, half, half + 1):
        if h > 0:
            s = str(h)
            found.add(int(s + (s[:-1] if odd else s)[::-1]))
    return [c for c in found if 1 <= c < LIMIT]


def minimum_cost(nums: list[int]) -> int:
    # Wrong on purpose: tries only the palindrome just below the middle value, never the one above it.
    target = sorted(nums)[len(nums) // 2]
    below = max(c for c in palindromes_near(target) if c <= target)
    return sum(abs(x - below) for x in nums)
