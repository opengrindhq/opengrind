def concatenated_divisibility(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: sort ascending, then give up unless that one order works.
    order = sorted(nums)
    joined = int(''.join(map(str, order)))
    return order if joined % k == 0 else []
