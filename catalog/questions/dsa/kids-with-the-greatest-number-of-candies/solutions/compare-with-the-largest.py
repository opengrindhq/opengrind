def kids_with_candies(candies: list[int], extra_candies: int) -> list[bool]:
    largest = 0
    for count in candies:
        largest = max(largest, count)

    result = []
    for count in candies:
        total = count + extra_candies
        result.append(total >= largest)
    return result
