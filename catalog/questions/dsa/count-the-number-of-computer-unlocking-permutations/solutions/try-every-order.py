import sys


def count_unlocking_permutations(complexity: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(complexity)
    # The search goes one call deeper for each computer; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), n + 100))
    order = [0]  # unlocked so far, in order
    finished = 0

    def unlock(locked):
        nonlocal finished
        if locked == 0:
            number = finished + 1  # which finished order this is
            finished = number
            return
        for i in range(1, n):
            if i in order:
                continue
            can_open = False
            for j in order:
                if j < i and complexity[j] < complexity[i]:
                    can_open = True
                    break
            if can_open:
                order.append(i)
                unlock(locked - 1)
                order.pop()

    unlock(n - 1)
    return finished % MOD
