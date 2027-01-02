def shift_distance(s: str, t: str, next_cost: list[int], previous_cost: list[int]) -> int:
    total = 0
    for i in range(len(s)):
        a = ord(s[i]) - 97
        b = ord(t[i]) - 97
        ahead = (b - a) % 26  # shifts needed going forward
        back = (a - b) % 26   # shifts needed going backward
        forward = 0
        for step in range(ahead):
            up = (a + step) % 26  # the letter this shift leaves
            forward += next_cost[up]
        backward = 0
        for step in range(back):
            down = (a - step) % 26
            backward += previous_cost[down]
        cheaper = min(forward, backward)
        total += cheaper
    return total
