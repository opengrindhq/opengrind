LIMIT = 10**9


def palindromes_near(target: int) -> list[int]:
    # Always holds the nearest palindrome on each side of target, plus a few farther out that do no harm.
    digits = str(target)
    length = len(digits)
    odd = length % 2 == 1
    half = int(digits[: (length + 1) // 2])
    # The palindromes where the number of digits changes: 99, 999 and 1001 for a target of three digits.
    found = {10 ** (length - 1) - 1, 10 ** length - 1, 10 ** length + 1}
    for h in (half - 1, half, half + 1):
        if h > 0:
            front = str(h)
            back = (front[:-1] if odd else front)[::-1]
            palindrome = int(front + back)
            found.add(palindrome)
    return sorted(c for c in found if 1 <= c < LIMIT)


def minimum_cost(nums: list[int]) -> int:
    target = sorted(nums)[len(nums) // 2]
    best = None
    for y in palindromes_near(target):
        distances = [abs(x - y) for x in nums]
        cost = sum(distances)
        if best is None or cost < best:
            best = cost
    return best
