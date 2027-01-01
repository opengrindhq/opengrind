def maximum_length(nums: list[int]) -> int:
    n = len(nums)
    parity = [x % 2 for x in nums]
    # The longest good list ending at nums[i], with every pair sum even and with every pair sum odd.
    # A number alone is a list of 1.
    even = [1] * n
    odd = [1] * n
    for i in range(n):
        for j in range(i):
            if parity[j] == parity[i]:
                even[i] = max(even[i], even[j] + 1)
            else:
                odd[i] = max(odd[i], odd[j] + 1)
    return max(max(even), max(odd))
