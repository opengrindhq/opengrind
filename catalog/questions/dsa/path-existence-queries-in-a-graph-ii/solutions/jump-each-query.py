def path_lengths(nums: list[int], max_diff: int, queries: list[list[int]]) -> list[int]:
    n = len(nums)
    # far[i] is the last node one edge can reach from i. Values are sorted, so that is a run.
    far = [0] * n
    j = 0
    for i in range(n):
        j = max(j, i)
        limit = nums[i] + max_diff
        while j + 1 < n and nums[j + 1] <= limit:
            j += 1
        far[i] = j
    answers = []
    for u, v in queries:
        if u > v:
            u, v = v, u
        cur, steps = u, 0
        while cur < v:
            steps += 1
            landing = far[cur]
            if landing == cur:
                # No edge goes past this node, so v is out of reach.
                steps = -1
                break
            cur = landing
        answers.append(steps)
    return answers
