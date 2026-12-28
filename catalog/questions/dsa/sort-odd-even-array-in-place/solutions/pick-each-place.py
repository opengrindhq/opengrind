def goes_before(a: int, b: int) -> bool:
    if a % 2 != b % 2:
        return a % 2 == 1  # an odd value goes before an even one
    return a > b if a % 2 == 1 else a < b


def sort_odd_even(nums: list[int]) -> None:
    for place in range(len(nums)):
        best = place
        for j in range(place + 1, len(nums)):
            if goes_before(nums[j], nums[best]):
                best = j
        nums[place], nums[best] = nums[best], nums[place]
