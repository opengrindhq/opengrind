def collect(nums: list[int], even_group: list[int], odd_group: list[int]) -> None:
    for i in range(len(nums)):
        if i % 2 == 0:
            even_group.append(nums[i])
        else:
            odd_group.append(nums[i])


def sort_even_odd(nums: list[int]) -> list[int]:
    evens, odds = [], []
    collect(nums, evens, odds)
    result = [0] * len(nums)

    # Each group is sorted on its own, so the two never mix.
    evens.sort()
    odds.sort(reverse=True)

    for i in range(len(nums)):
        k = i // 2  # how many positions of the same group come before i
        result[i] = evens[k] if i % 2 == 0 else odds[k]
    return result
