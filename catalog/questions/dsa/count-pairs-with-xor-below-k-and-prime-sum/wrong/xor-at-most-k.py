def count_pairs(nums: list[int], k: int) -> int:
    # Wrong on purpose: XOR is compared with <= instead of <.
    limit = 2000
    is_prime = [True] * (limit + 1)
    is_prime[0] = False
    is_prime[1] = False
    for p in range(2, int(limit ** 0.5) + 1):
        if is_prime[p]:
            for m in range(p * p, limit + 1, p):
                is_prime[m] = False
    count = 0
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            if (nums[i] ^ nums[j]) <= k and is_prime[nums[i] + nums[j]]:
                count += 1
    return count
