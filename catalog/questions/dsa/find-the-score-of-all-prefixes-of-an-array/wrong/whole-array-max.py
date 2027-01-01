def find_prefix_score(nums):
    # Wrong on purpose: adds the largest value in the whole array to every position, not the largest value up to that position.
    biggest = max(nums)
    total = 0
    answer = []
    for x in nums:
        converted = x + biggest
        total += converted
        answer.append(total)
    return answer
