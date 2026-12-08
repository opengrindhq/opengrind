def min_operations(nums: list[int], target: int) -> int:
    # Wrong on purpose: leftover small copies are never combined into the next power.
    if sum(nums) < target:
        return -1
    count = [0] * 65
    for v in nums:
        count[v.bit_length() - 1] += 1
    ops = 0
    for bit in range(63):
        if (target >> bit) & 1:
            if count[bit] == 0:
                higher = bit + 1
                while higher < 64 and count[higher] == 0:
                    higher += 1
                if higher == 64:
                    return -1
                ops += higher - bit
                count[higher] -= 1
                for k in range(bit + 1, higher):
                    count[k] += 1
                count[bit] += 2
            count[bit] -= 1
    return ops
