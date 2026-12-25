def distribute_candies(candy_type: list[int]) -> int:
    half = len(candy_type) // 2  # how many candies she eats
    ordered = sorted(candy_type)  # a sorted copy: equal types end up side by side
    types = 1  # the first candy starts the first type
    for i in range(1, len(ordered)):
        before = ordered[i - 1]
        value = ordered[i]
        if value != before:
            types += 1
    return min(types, half)
