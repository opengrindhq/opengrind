def sort_people(names: list[str], heights: list[int]) -> list[str]:
    pairs = sorted(zip(heights, names), reverse=True)
    return [name for _, name in pairs]
