from typing import List


def coin_change(coins: List[int], amount: int) -> int:
    order = sorted(set(coins), reverse=True)

    def first_way(rest, used):
        # Depth-first, biggest coin first; the first complete payment wins.
        if rest == 0:
            return used
        for coin in order:
            if coin <= rest:
                found = first_way(rest - coin, used + 1)
                if found != -1:
                    return found
        return -1

    return first_way(amount, 0)
