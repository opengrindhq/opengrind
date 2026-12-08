def smallest_trimmed_numbers(nums, queries):
    answer = []
    for k, trim in queries:
        # Strings of one length compare like the numbers they stand for; equal ones fall back to the index.
        order = sorted(range(len(nums)), key=lambda i: (nums[i][-trim:], i))
        answer.append(order[k - 1])
    return answer
