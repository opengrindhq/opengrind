def alien_order(words: list[str], k: int) -> str:
    letters = [chr(97 + n) for n in range(k)]
    arrows = []  # (x, y): x comes before y, each fact once
    for w in range(len(words) - 1):
        first, second = words[w], words[w + 1]
        for i in range(min(len(first), len(second))):
            x, y = first[i], second[i]
            if x != y:
                # The first letters that differ decide. The rest of the two words says nothing.
                if (x, y) not in arrows:
                    arrows.append((x, y))
                break
        else:
            if len(first) > len(second):
                return ""  # a word comes after a shorter word it starts with: no order can fix that
    order = []
    while len(order) < k:
        free = None
        for c in letters:
            # c is free when no arrow reaches it from a letter not yet placed
            if c not in order and not any(y == c and x not in order for x, y in arrows):
                free = c
                break
        if free is None:
            return ""
        order.append(free)
    return "".join(order)
