def find_kth_number(n: int, k: int) -> int:
    cur = 1
    k -= 1  # the number 1 is already the first in order
    while k > 0:
        # Count the numbers from 1 to n that start with cur: cur itself, then the blocks
        # 10*cur..10*cur+9, 100*cur..100*cur+99, and so on, each capped at n.
        steps = 0
        low = high = cur
        while low <= n:
            steps += min(high, n) - low + 1
            low *= 10
            high = high * 10 + 9
        if steps <= k:
            cur += 1  # skip the whole block of numbers that start with cur
            k -= steps
        else:
            cur *= 10  # the answer starts with cur, so go one digit deeper
            k -= 1
    return cur
