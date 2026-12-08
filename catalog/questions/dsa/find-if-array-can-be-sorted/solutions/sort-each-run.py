def can_sort_array(nums: list[int]) -> bool:
    def set_bits(x: int) -> int:
        return bin(x).count("1")

    result: list[int] = []
    i = 0
    while i < len(nums):
        bits = set_bits(nums[i])
        j = i
        run = []
        while j < len(nums) and set_bits(nums[j]) == bits:
            run.append(nums[j])
            j += 1
        result.extend(sorted(run))
        i = j
    return all(result[k] <= result[k + 1] for k in range(len(result) - 1))
