def smallest_trimmed_numbers(nums, queries):
    answer = []
    for k, trim in queries:
        # Strings of one length compare like the numbers they stand for; equal ones fall back to the index.
        pairs = [(num[-trim:], i) for i, num in enumerate(nums)]
        pairs.sort()
        trimmed, index = pairs[k - 1]
        answer.append(index)
    return answer
