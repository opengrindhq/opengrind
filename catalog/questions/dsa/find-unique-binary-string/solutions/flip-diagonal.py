def find_different_binary_string(nums: list[str]) -> str:
    # Bit i of the answer is the opposite of bit i of nums[i], so it differs from every string in nums.
    return "".join("1" if nums[i][i] == "0" else "0" for i in range(len(nums)))
