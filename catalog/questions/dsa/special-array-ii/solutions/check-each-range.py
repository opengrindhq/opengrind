def is_array_special(nums: list[int], queries: list[list[int]]) -> list[bool]:
    answer = []
    for left, right in queries:
        special = True
        for i in range(left + 1, right + 1):
            if (nums[i] - nums[i - 1]) % 2 == 0:
                special = False
        answer.append(special)
    return answer
