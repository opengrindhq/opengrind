def number_game(nums: list[int]) -> list[int]:
    ordered = sorted(nums)
    arr = []
    for i in range(0, len(ordered), 2):
        arr.append(ordered[i + 1])
        arr.append(ordered[i])
    return arr
