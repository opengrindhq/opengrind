def max_coins(heroes: list[int], monsters: list[int], coins: list[int]) -> list[int]:
    answer = []
    for hero in heroes:
        total = 0
        for power, reward in zip(monsters, coins):
            if power <= hero:
                total += reward
        answer.append(total)
    return answer
