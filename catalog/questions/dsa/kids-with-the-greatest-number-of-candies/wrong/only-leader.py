def kids_with_candies(candies: list[int], extra_candies: int) -> list[bool]:
    # Wrong on purpose: only the kids already at the top count as true; the spare candies are ignored.
    most = max(candies)
    return [count == most for count in candies]
