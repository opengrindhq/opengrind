def reverse_pairs(nums: list[int]) -> int:
    a = list(nums)
    n = len(a)
    count = 0
    width = 1
    while width < n:
        for lo in range(0, n - width, 2 * width):
            mid = lo + width
            hi = min(lo + 2 * width, n)
            # Both halves are sorted: count the qualifying right numbers for each left number.
            j = mid
            for i in range(lo, mid):
                while j < hi and a[i] > 2 * a[j]:
                    j += 1
                count += j - mid
            # Merge the two sorted halves.
            merged = []
            left, right = lo, mid
            while left < mid and right < hi:
                if a[left] <= a[right]:
                    merged.append(a[left])
                    left += 1
                else:
                    merged.append(a[right])
                    right += 1
            merged.extend(a[left:mid])
            merged.extend(a[right:hi])
            a[lo:hi] = merged
        width *= 2
    return count
