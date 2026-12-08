def max_and_sum(nums: list[int], num_slots: int) -> int:
    # Wrong on purpose: each number takes the open slot that scores it the most right now.
    room = [2] * num_slots
    total = 0
    for x in nums:
        open_slots = [slot for slot in range(1, num_slots + 1) if room[slot - 1] > 0]
        slot = max(open_slots, key=lambda s: (x & s, -s))
        room[slot - 1] -= 1
        total += x & slot
    return total
