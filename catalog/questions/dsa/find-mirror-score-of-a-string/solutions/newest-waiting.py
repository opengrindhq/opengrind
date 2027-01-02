def calculate_score(s: str) -> int:
    waiting = [[] for _ in range(26)]
    total = 0
    for i, ch in enumerate(s):
        letter = ord(ch) - ord("a")
        mirror = 25 - letter
        if waiting[mirror]:
            j = waiting[mirror].pop()
            distance = i - j
            total += distance
        else:
            waiting[letter].append(i)
    return total
