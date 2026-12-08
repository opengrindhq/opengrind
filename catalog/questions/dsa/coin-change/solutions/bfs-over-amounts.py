from collections import deque
from typing import List


def coin_change(coins: List[int], amount: int) -> int:
    if amount == 0:
        return 0
    seen = [False] * (amount + 1)
    seen[amount] = True
    queue = deque([amount])
    used = 0
    while queue:
        used += 1
        for _ in range(len(queue)):
            rest = queue.popleft()
            for coin in coins:
                left = rest - coin
                if left == 0:
                    return used
                if left > 0 and not seen[left]:
                    seen[left] = True
                    queue.append(left)
    return -1
