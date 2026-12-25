def min_increment_for_unique(nums: list[int]) -> int:
    taken = set()
    moves = 0
    for x in nums:
        slot = x
        while slot in taken:
            slot += 1
        taken.add(slot)
        distance = slot - x
        moves += distance
    return moves
