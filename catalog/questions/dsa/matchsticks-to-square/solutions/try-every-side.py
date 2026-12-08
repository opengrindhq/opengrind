def makesquare(matchsticks: list[int]) -> bool:
    total = sum(matchsticks)
    if total % 4:
        return False
    side = total // 4
    sides = [0, 0, 0, 0]

    def place(i: int) -> bool:
        if i == len(matchsticks):
            return all(length == side for length in sides)
        for k in range(4):
            sides[k] += matchsticks[i]
            if place(i + 1):
                return True
            sides[k] -= matchsticks[i]
        return False

    return place(0)
