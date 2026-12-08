LIMIT = 10**9


def palindromes_near(x: int) -> list[int]:
    # The palindromes just below and just above x have one of these forms.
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
    target = sorted(nums)[len(nums) // 2]
    return min(sum(abs(x - y) for x in nums) for y in palindromes_near(target))
