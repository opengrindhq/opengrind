def smallest_missing_value_subtree(parents, nums):
    n = len(parents)
    answers = [1] * n
    if 1 not in nums:
        return answers

    node = nums.index(1)
    collected = set()
    missing = 1
    while node != -1:
        collected.add(nums[node])
        while missing in collected:
            missing += 1
        answers[node] = missing
        node = parents[node]
    return answers
