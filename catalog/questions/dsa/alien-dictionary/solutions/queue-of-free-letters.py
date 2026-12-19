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
    after = {c: [] for c in letters}  # the letters each one must come before
    waiting = {c: 0 for c in letters}  # how many letters must still come before each one
    for x, y in arrows:
        after[x].append(y)
        waiting[y] += 1
    ready = [c for c in letters if waiting[c] == 0]
    order = []
    while ready:
        placed = ready.pop()
        order.append(placed)
        for later in after[placed]:
            waiting[later] -= 1
            if waiting[later] == 0:
                ready.append(later)
    return "".join(order) if len(order) == k else ""
