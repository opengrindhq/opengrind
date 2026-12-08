def find_prefix_score(nums):
    answer = []
    for end in range(1, len(nums) + 1):
        largest = 0
        total = 0
        for x in nums[:end]:
            largest = max(largest, x)
            total += x + largest
        answer.append(total)
    return answer
