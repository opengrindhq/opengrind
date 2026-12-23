def number_of_subarrays(nums: list[int], k: int) -> int:
    seen = [0] * (len(nums) + 1)  # seen[c]: how many times the running odd count has been c
    seen[0] = 1  # the count before the first number
    odd = 0
    count = 0
    for x in nums:
        odd += x % 2
        need = odd - k  # the odd count just before a nice piece that ends here
        found = seen[need] if need >= 0 else 0
        count += found
        seen[odd] += 1
    return count
