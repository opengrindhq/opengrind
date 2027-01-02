def calculate_score(s: str) -> int:
    marked = [False] * len(s)
    total = 0
    for i, ch in enumerate(s):
        letter = ord(ch) - ord("a")
        mirror = 25 - letter
        j = i - 1
        while j >= 0 and (marked[j] or ord(s[j]) - ord("a") != mirror):
            j -= 1
        if j >= 0:
            distance = i - j
            marked[i] = True
            marked[j] = True
            total += distance
    return total
