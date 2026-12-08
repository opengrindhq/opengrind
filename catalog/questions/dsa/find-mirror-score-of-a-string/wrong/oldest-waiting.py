from collections import deque


def calculate_score(s: str) -> int:
    waiting = [deque() for _ in range(26)]
    total = 0
    for i, ch in enumerate(s):
        letter = ord(ch) - ord("a")
        mirror = 25 - letter
        if waiting[mirror]:
            total += i - waiting[mirror].popleft()
        else:
            waiting[letter].append(i)
    return total
