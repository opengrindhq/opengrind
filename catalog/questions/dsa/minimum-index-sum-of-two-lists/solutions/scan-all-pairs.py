def find_restaurant(list1: list[str], list2: list[str]) -> list[str]:
    best = None
    result = []
    for i, first in enumerate(list1):
        for j, second in enumerate(list2):
            if first != second:
                continue
            total = i + j
            if best is None or total < best:
                best = total
                result = [first]
            elif total == best:
                result.append(first)
    return result
