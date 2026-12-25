def find_restaurant(list1: list[str], list2: list[str]) -> list[str]:
    position = {name: i for i, name in enumerate(list1)}
    best = None
    result = []
    for j, name in enumerate(list2):
        i = position.get(name, -1)
        if i < 0:
            continue
        total = i + j
        if best is None or total < best:
            best = total
            result = [name]
        elif total == best:
            result.append(name)
    return result
