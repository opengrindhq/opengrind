def maximize_greatness(nums: list[int]) -> int:
    a = sorted(nums)
    waiting = 0  # index of the smallest value still waiting to be beaten
    wins = 0
    for value in a:
        target = a[waiting]
        if value > target:
            waiting += 1
            wins += 1
    return wins
