def divide_players(skill):
    n = len(skill)
    if (2 * sum(skill)) % n:
        return -1
    target = 2 * sum(skill) // n
    left = list(skill)
    total = 0
    while left:
        x = left.pop()
        for j, y in enumerate(left):
            if x + y == target:
                total += x * y
                left.pop(j)
                break
        else:
            return -1
    return total
