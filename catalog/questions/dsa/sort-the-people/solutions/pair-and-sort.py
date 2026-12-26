def sort_people(names: list[str], heights: list[int]) -> list[str]:
    pairs = list(zip(heights, names))
    pairs.sort(reverse=True)  # the height decides the place, and the name moves with it
    result = []
    for height, name in pairs:
        result.append(name)
    return result
