def max_coins(heroes: list[int], monsters: list[int], coins: list[int]) -> list[int]:
    answer = []
    for h in heroes:
        total = 0
        for power, c in zip(monsters, coins):
            if power <= h:
                total += c
        answer.append(total)
    return answer
