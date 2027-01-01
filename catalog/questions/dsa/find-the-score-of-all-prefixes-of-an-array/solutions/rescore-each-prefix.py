def find_prefix_score(nums):
    answer = []
    for end in range(len(nums)):
        largest = 0
        converted = []  # the conversion array of this prefix, built from the start
        for x in nums[:end + 1]:
            largest = max(largest, x)
            converted.append(x + largest)
        total = sum(converted)
        answer.append(total)
    return answer
