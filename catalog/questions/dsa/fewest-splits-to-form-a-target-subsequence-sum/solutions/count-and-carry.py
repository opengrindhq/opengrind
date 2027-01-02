def min_operations(nums: list[int], target: int) -> int:
    if sum(nums) < target:
        return -1
    # count[k] is how many copies of 2 to the power k are available, including carried pairs.
    count = [0] * 65
    for v in nums:
        count[v.bit_length() - 1] += 1
    ops = 0
    for bit in range(target.bit_length()):
        needed = (target >> bit) & 1
        if needed:
            if count[bit] == 0:
                # Split the nearest bigger power that has a copy, one level at a time.
                higher = bit + 1
                while higher < 64 and count[higher] == 0:
                    higher += 1
                if higher == 64:
                    return -1
                splits = higher - bit
                ops += splits
                count[higher] -= 1
                for k in range(bit + 1, higher):
                    count[k] += 1
                count[bit] += 2
            count[bit] -= 1
        # Leftover copies of this power pair up into the next one at no cost.
        pairs = count[bit] // 2
        count[bit] -= 2 * pairs
        count[bit + 1] += pairs
    return ops
