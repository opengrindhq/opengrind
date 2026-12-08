def smallest_trimmed_numbers(nums, queries):
    # Wrong on purpose: when two trimmed numbers tie, the later index is put first.
    answer = []
    for k, trim in queries:
        order = sorted(range(len(nums)), key=lambda i: (nums[i][-trim:], -i))
        answer.append(order[k - 1])
    return answer
