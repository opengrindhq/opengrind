def sort_people(names: list[str], heights: list[int]) -> list[str]:
    # Wrong on purpose: heights are looked up by name, so a repeated name keeps only its last height.
    height_of = {}
    for name, height in zip(names, heights):
        height_of[name] = height
    result = sorted(names, key=lambda name: height_of[name], reverse=True)
    return result
