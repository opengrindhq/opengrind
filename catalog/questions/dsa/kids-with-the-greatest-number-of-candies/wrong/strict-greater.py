def kids_with_candies(candies: list[int], extra_candies: int) -> list[bool]:
    # Wrong on purpose: a tie with the richest kid is marked false.
    most = max(candies)
    return [count + extra_candies > most for count in candies]
