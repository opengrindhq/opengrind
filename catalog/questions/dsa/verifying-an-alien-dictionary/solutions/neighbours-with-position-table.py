def is_alien_sorted(words: list[str], order: str) -> bool:
    position = {ch: i for i, ch in enumerate(order)}
    for w in range(len(words) - 1):
        a, b = words[w], words[w + 1]
        decided = False
        for k in range(min(len(a), len(b))):
            x, y = position[a[k]], position[b[k]]
            if x != y:
                if x > y:
                    return False
                decided = True
                break
        # No difference inside the shorter word: the longer one must not come first.
        if not decided and len(a) > len(b):
            return False
    return True
