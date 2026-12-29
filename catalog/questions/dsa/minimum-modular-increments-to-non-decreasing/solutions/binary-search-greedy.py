def min_increments(modulus: int, values: list[int]) -> int:
    low, high = 0, modulus - 1
    while low < high:
        mid = (low + high) // 2
        # With at most mid bumps each, can the values land in order?
        works = True
        floor = 0  # the lowest number the next value may land on
        for value in values:
            need = (floor - value) % modulus  # bumps from value to the floor, past the top if it must
            if need <= mid:
                continue  # it lands on the floor
            if value > floor:
                floor = value  # it can't reach the floor, so it stays and raises it
            else:
                works = False  # it is below the floor and can't climb that far
                break
        if works:
            high = mid  # every larger limit works too; mid may still be the smallest
        else:
            low = mid + 1  # mid is too small, so every smaller limit is too
    return low
