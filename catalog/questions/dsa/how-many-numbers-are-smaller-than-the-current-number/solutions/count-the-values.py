def smaller_numbers_than_current(nums: list[int]) -> list[int]:
    count = [0] * 101
    for x in nums:
        count[x] += 1
    # smaller[v] is how many numbers in the list are below v, for each v in the list.
    smaller = [0] * 101
    total = 0
    for v in range(101):
        if count[v] > 0:
            smaller[v] = total
            total += count[v]
    answer = []
    for x in nums:
        answer.append(smaller[x])
    return answer
