def max_coins(heroes: list[int], monsters: list[int], coins: list[int]) -> list[int]:
    # Sort positions, so each monster keeps its own coins.
    order = sorted(range(len(monsters)), key=lambda i: monsters[i])
    powers = [monsters[i] for i in order]
    rewards = [coins[i] for i in order]
    totals = [0]  # totals[k] is the coins of the k weakest monsters
    for reward in rewards:
        totals.append(totals[-1] + reward)

    answer = []
    for hero in heroes:
        # The hero beats the first lo monsters, and none from index hi on.
        lo, hi = 0, len(powers)
        while lo < hi:
            mid = (lo + hi) // 2
            if powers[mid] <= hero:
                lo = mid + 1
            else:
                hi = mid
        answer.append(totals[lo])
    return answer
