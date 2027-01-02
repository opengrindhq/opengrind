def find_lonely(nums: list[int]) -> list[int]:
    lonely = []
    for x in nums:
        below = x - 1
        above = x + 1
        copies = 0
        touching = 0
        for other in nums:
            if other == x:
                copies += 1
            elif other == below or other == above:
                touching += 1
        if copies == 1 and touching == 0:
            lonely.append(x)
    return lonely
