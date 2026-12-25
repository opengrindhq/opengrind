def distribute_candies(candy_type: list[int]) -> int:
    half = len(candy_type) // 2  # how many candies she eats
    types = set()  # each type once, however many candies have it
    for candy in candy_type:
        types.add(candy)
    return min(len(types), half)
