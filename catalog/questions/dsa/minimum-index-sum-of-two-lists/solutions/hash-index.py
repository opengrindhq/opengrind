def find_restaurant(list1: list[str], list2: list[str]) -> list[str]:
    position = {name: i for i, name in enumerate(list1)}
    best = None
    result = []
    for j, name in enumerate(list2):
        if name not in position:
            continue
        total = position[name] + j
        if best is None or total < best:
            best = total
            result = [name]
        elif total == best:
            result.append(name)
    return result
