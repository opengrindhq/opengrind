def is_array_special(nums: list[int], queries: list[list[int]]) -> list[bool]:
    bad_so_far = [0] * len(nums)
    for i in range(1, len(nums)):
        same_parity = (nums[i] - nums[i - 1]) % 2 == 0
        bad_so_far[i] = bad_so_far[i - 1] + (1 if same_parity else 0)
    answers = []
    for left, right in queries:
        # Wrong on purpose: takes away the count before left, so the pair that ends at left stays in.
        up_to_right = bad_so_far[right]
        taken_away = bad_so_far[left - 1] if left > 0 else 0
        bad_inside = up_to_right - taken_away
        answers.append(bad_inside == 0)
    return answers
