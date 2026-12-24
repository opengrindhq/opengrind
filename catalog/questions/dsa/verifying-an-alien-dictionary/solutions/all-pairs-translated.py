def is_alien_sorted(words: list[str], order: str) -> bool:
    position = {ch: i for i, ch in enumerate(order)}
    keys = [[position[ch] for ch in word] for word in words]
    for i in range(len(keys)):
        for j in range(i + 1, len(keys)):
            # Lists of numbers compare place by place, and a shorter prefix comes first.
            if keys[i] > keys[j]:
                return False
    return True
