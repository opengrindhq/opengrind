def min_bitwise_array(nums: list[int]) -> list[int]:
    ans = []
    for p in nums:
        # Try x = 0, 1, 2, ... until x OR x + 1 is p.
        found = -1
        x = 0
        while x <= p:
            if x | (x + 1) == p:
                found = x
                break
            x += 1
        ans.append(found)
    return ans
