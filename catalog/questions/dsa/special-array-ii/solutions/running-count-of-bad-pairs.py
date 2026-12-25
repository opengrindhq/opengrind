def is_array_special(nums: list[int], queries: list[list[int]]) -> list[bool]:
    # bad_so_far[i] counts the neighbouring pairs, ending at index i or before it, whose two numbers share a parity.
    bad_so_far = [0] * len(nums)
    for i in range(1, len(nums)):
        prev = nums[i - 1]
        cur = nums[i]
        same_parity = (cur - prev) % 2 == 0
        adds = 1 if same_parity else 0
        bad_so_far[i] = bad_so_far[i - 1] + adds
    answers = []
    for left, right in queries:
        # The pair ending at left starts outside the range, so taking away the count at left is right.
        up_to_right = bad_so_far[right]
        up_to_left = bad_so_far[left]
        bad_inside = up_to_right - up_to_left
        answers.append(bad_inside == 0)
    return answers
