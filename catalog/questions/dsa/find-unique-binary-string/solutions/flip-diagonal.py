def find_different_binary_string(nums: list[str]) -> str:
    answer = ""
    for i in range(len(nums)):
        bit = nums[i][i]
        # The opposite bit makes the answer differ from nums[i] at position i.
        opposite = "1" if bit == "0" else "0"
        answer += opposite
    return answer
