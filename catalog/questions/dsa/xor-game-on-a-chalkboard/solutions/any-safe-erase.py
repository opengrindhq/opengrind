def xor_game(nums: list[int]) -> bool:
    size = len(nums)
    total = 0
    for x in nums:
        total ^= x
    if total == 0:
        return True

    erased = [False] * size
    turn = 0
    while True:
        player = "Alice" if turn % 2 == 0 else "Bob"
        count = size - turn
        lefts = [None] * size
        safe = -1
        for i in range(size):
            if erased[i]:
                continue
            lefts[i] = total ^ nums[i]
            if lefts[i] != 0 and safe == -1:
                safe = i
        if safe == -1:
            return player == "Bob"
        pick = nums[safe]
        erased[safe] = True
        total = lefts[safe]
        turn += 1
