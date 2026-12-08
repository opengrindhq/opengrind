def min_swap(nums1: list[int], nums2: list[int]) -> int:
  n = len(nums1)
  swaps = 0
  for i in range(n):
    if nums1[i] > nums2[i]:
      swaps += 1
  return min(swaps, n - swaps)
