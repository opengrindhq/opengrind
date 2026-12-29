def max_and_sum(nums: list[int], num_slots: int) -> int:
    # Wrong on purpose: each number takes the open slot that scores it the most right now.
    slots = [[] for _ in range(num_slots)]
    total = 0
    for x in nums:
        gains = [x & s for s in range(1, num_slots + 1)]
        open_slots = [s for s in range(1, num_slots + 1) if len(slots[s - 1]) < 2]
        slot = max(open_slots, key=lambda s: (x & s, -s))
        gain = x & slot
        slots[slot - 1].append(x)
        total += gain
    return total
