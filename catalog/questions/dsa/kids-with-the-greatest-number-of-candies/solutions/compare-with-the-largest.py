def kids_with_candies(candies: list[int], extra_candies: int) -> list[bool]:
    most = max(candies)
    return [count + extra_candies >= most for count in candies]
