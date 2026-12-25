def min_swap(nums1: list[int], nums2: list[int]) -> int:
  n = len(nums1)
  kept = 0
  swapped = 1

  for i in range(1, n):
    straight = nums1[i - 1] < nums1[i] and nums2[i - 1] < nums2[i]
    crossed = nums1[i - 1] < nums2[i] and nums2[i - 1] < nums1[i]
    new_kept = float("inf")
    new_swapped = float("inf")

    if straight:
      new_kept = min(new_kept, kept)
      new_swapped = min(new_swapped, swapped + 1)

    if crossed:
      new_kept = min(new_kept, swapped)
      new_swapped = min(new_swapped, kept + 1)

    kept, swapped = new_kept, new_swapped

  return min(kept, swapped)
