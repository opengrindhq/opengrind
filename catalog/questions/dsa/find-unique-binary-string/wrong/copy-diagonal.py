def find_different_binary_string(nums: list[str]) -> str:
    # Wrong on purpose: copies the diagonal instead of flipping it.
    return "".join(nums[i][i] for i in range(len(nums)))
