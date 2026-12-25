def smaller_numbers_than_current(nums: list[int]) -> list[int]:
    answer = []
    for x in nums:
        smaller = 0
        for y in nums:
            if y < x:
                smaller += 1
        answer.append(smaller)
    return answer
