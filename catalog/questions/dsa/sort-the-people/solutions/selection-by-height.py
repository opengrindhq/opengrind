def sort_people(names: list[str], heights: list[int]) -> list[str]:
    remaining = list(range(len(names)))
    result = []
    while remaining:
        tallest = max(remaining, key=lambda i: heights[i])
        remaining.remove(tallest)
        result.append(names[tallest])
    return result
