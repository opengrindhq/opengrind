def minimum_replacement(nums: list[int]) -> int:
    ops = 0
    limit = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        x = nums[i]
        if x <= limit:
            limit = x
        else:
            parts = 1
            largest = x
            while largest > limit:
                parts += 1
                # Cut x evenly: its largest piece is x / parts, rounded up.
                largest = -(-x // parts)
            cuts = parts - 1
            ops += cuts
            smallest = x // parts
            limit = smallest
    return ops
