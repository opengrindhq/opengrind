def smallest_missing_value_subtree(parents, nums):
    n = len(parents)
    children = [[] for _ in range(n)]
    for child in range(1, n):
        children[parents[child]].append(child)

    answers = [1] * n
    for person in range(n):
        collected = set()
        stack = [person]
        while stack:
            member = stack.pop()
            collected.add(nums[member])
            stack.extend(children[member])
        missing = 1
        while missing in collected:
            missing += 1
        answers[person] = missing
    return answers
