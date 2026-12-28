def find_pairs_with_sum(nums: list[int], target: int) -> list[list[int]]:
    result = []
    left, right = 0, len(nums) - 1
    while left < right:
        low, high = nums[left], nums[right]
        total = low + high
        if total < target:
            left += 1
        elif total > target:
            right -= 1
        elif low == high:
            # Sorted, so everything from left to right is one value: any two of them pair up.
            count = right - left + 1
            others = count - 1
            pairs = count * others // 2
            result.extend([[low, high] for _ in range(pairs)])
            break
        else:
            i = left
            while nums[i] == low:
                i += 1
            j = right
            while nums[j] == high:
                j -= 1
            # Every copy of low pairs with every copy of high.
            low_count = i - left
            high_count = right - j
            pairs = low_count * high_count
            result.extend([[low, high] for _ in range(pairs)])
            left, right = i, j
    return result
