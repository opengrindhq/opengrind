def minimum_cost(nums: list[int]) -> int:
    best = None
    for length in range(1, 10):
        half_length = (length + 1) // 2
        # The front half fixes the whole palindrome, so walk the front halves.
        for half in range(10 ** (half_length - 1), 10 ** half_length):
            front = str(half)
            back = (front[:-1] if length % 2 else front)[::-1]
            y = int(front + back)
            cost = sum(abs(x - y) for x in nums)
            if best is None or cost < best:
                best = cost
    return best
