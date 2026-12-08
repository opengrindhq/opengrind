def smallest_missing_value_subtree(parents, nums):
    n = len(parents)
    children = [[] for _ in range(n)]
    for person in range(1, n):
        children[parents[person]].append(person)

    answers = [1] * n
    if 1 not in nums:
        return answers

    node = nums.index(1)
    collected = set()
    missing = 1
    came_from = -1
    while node != -1:
        collected.add(nums[node])
        # The branches under this node other than the one we came from are new to the walk.
        for other in children[node]:
            if other == came_from:
                continue
            stack = [other]
            while stack:
                person = stack.pop()
                collected.add(nums[person])
                stack.extend(children[person])
        while missing in collected:
            missing += 1
        answers[node] = missing
        came_from, node = node, parents[node]
    return answers
