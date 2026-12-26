def is_array_special(nums: list[int], queries: list[list[int]]) -> list[bool]:
    answers = []
    for left, right in queries:
        special = True
        for i in range(left + 1, right + 1):
            prev = nums[i - 1]
            cur = nums[i]
            same_parity = (cur - prev) % 2 == 0
            if same_parity:
                special = False
        answers.append(special)
    return answers
