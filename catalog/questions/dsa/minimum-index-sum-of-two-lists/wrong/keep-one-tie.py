def find_restaurant(list1: list[str], list2: list[str]) -> list[str]:
    # Wrong on purpose: a string that ties the least sum is never added to the answer.
    position = {name: i for i, name in enumerate(list1)}
    best = None
    result = []
    for j, name in enumerate(list2):
        if name in position:
            total = position[name] + j
            if best is None or total < best:
                best = total
                result = [name]
    return result
