def find_pairs_with_sum(nums: list[int], target: int) -> list[list[int]]:
    result = []
    left, right = 0, len(nums) - 1
    while left < right:
        total = nums[left] + nums[right]
        if total < target:
            left += 1
        elif total > target:
            right -= 1
        elif nums[left] == nums[right]:
            # Sorted, so everything from left to right is one value: any two of them pair up.
            count = right - left + 1
            result.extend([[nums[left], nums[right]] for _ in range(count * (count - 1) // 2)])
            break
        else:
            a, b = nums[left], nums[right]
            i = left
            while nums[i] == a:
                i += 1
            j = right
            while nums[j] == b:
                j -= 1
            # Every copy of a pairs with every copy of b.
            pairs = (i - left) * (right - j)
            result.extend([[a, b] for _ in range(pairs)])
            left, right = i, j
    return result
