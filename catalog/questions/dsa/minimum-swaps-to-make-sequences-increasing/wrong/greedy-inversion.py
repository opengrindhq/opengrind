def min_swap(nums1: list[int], nums2: list[int]) -> int:
  n = len(nums1)
  a = list(nums1)
  b = list(nums2)
  swaps = 0
  for i in range(1, n):
    if a[i] <= a[i - 1] or b[i] <= b[i - 1]:
      a[i], b[i] = b[i], a[i]
      swaps += 1
  return swaps
