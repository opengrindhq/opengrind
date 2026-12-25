def divide_players(skill):
    teams = len(skill) // 2
    everyone = sum(skill)
    if everyone % teams != 0:
        return -1
    target = everyone // teams
    left = list(skill)
    total = 0
    while left:
        player = left.pop()
        need = target - player
        partner = -1
        for k in range(len(left)):
            if left[k] == need:
                partner = k
                break
        if partner < 0:
            return -1
        left.pop(partner)
        product = player * need
        total += product
    return total
