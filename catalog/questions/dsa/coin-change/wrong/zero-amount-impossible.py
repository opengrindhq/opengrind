from typing import List


def coin_change(coins: List[int], amount: int) -> int:
    seen = {amount}
    frontier = [amount]
    used = 0
    while frontier:
        used += 1  # every payment uses at least one coin
        next_frontier = []
        for rest in frontier:
            for coin in coins:
                left = rest - coin
                if left == 0:
                    return used
                if left > 0 and left not in seen:
                    seen.add(left)
                    next_frontier.append(left)
        frontier = next_frontier
    return -1
