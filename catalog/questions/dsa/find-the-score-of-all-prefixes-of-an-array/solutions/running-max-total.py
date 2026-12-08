def find_prefix_score(nums):
    largest = 0  # the largest value up to the current position
    total = 0  # the score of the prefix so far
    answer = []
    for x in nums:
        if x > largest:
            largest = x
        total += x + largest
        answer.append(total)
    return answer
