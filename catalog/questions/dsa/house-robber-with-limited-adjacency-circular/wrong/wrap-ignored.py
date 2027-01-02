def max_circular_sum(nums: list[int]) -> int:
    # Wrong on purpose: treats the circle as a straight row, so the last and first positions never touch.
    # The best total for each way a choice can stand at this position, before the one pair is used, at it, and after it.
    none = float('-inf')
    out, alone, second, out_after, alone_after = 0, none, none, none, none
    for x in nums:
        out, alone, second, out_after, alone_after = (
            max(out, alone), out + x, alone + x, max(second, out_after, alone_after), out_after + x)
    return max(out, alone, second, out_after, alone_after)
