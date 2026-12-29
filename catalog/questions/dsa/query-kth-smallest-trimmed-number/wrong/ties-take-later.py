def smallest_trimmed_numbers(nums, queries):
    # Wrong on purpose: when two trimmed numbers tie, the later index is put first.
    answer = []
    for k, trim in queries:
        pairs = [(num[-trim:], i) for i, num in enumerate(nums)]
        pairs.sort(key=lambda pair: (pair[0], -pair[1]))
        trimmed, index = pairs[k - 1]
        answer.append(index)
    return answer
