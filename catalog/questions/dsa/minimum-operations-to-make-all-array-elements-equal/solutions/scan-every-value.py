def min_operations(nums: list[int], queries: list[int]) -> list[int]:
    answers = []
    for target in queries:
        steps = 0
        for value in nums:
            steps += abs(value - target)
        answers.append(steps)
    return answers
