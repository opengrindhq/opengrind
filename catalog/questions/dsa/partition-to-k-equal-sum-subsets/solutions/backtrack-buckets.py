def can_partition_k_subsets(nums: list[int], k: int) -> bool:
    total = sum(nums)
    if total % k:
        return False
    target = total // k
    nums = sorted(nums, reverse=True)
    if nums[0] > target:
        return False
    buckets = [0] * k

    def place(i: int) -> bool:
        if i == len(nums):
            return True
        x = nums[i]
        tried = set()
        for j in range(k):
            # Buckets with the same sum are interchangeable: try one of each.
            if buckets[j] + x <= target and buckets[j] not in tried:
                tried.add(buckets[j])
                buckets[j] += x
                if place(i + 1):
                    return True
                buckets[j] -= x
        return False

    return place(0)
