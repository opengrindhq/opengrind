def kth_smallest_product(nums1: list[int], nums2: list[int], k: int) -> int:
    products = []
    for x in nums1:
        for y in nums2:
            products.append(x * y)
    in_order = sorted(products)
    position = k - 1  # places are counted from 1, positions from 0
    return in_order[position]
