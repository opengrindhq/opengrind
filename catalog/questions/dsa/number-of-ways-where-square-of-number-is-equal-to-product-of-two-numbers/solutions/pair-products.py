def num_triplets(nums1: list[int], nums2: list[int]) -> int:
    def count(squared_side, pair_side):
        products = {}
        for j in range(len(pair_side)):
            for k in range(j + 1, len(pair_side)):
                product = pair_side[j] * pair_side[k]
                products[product] = products.get(product, 0) + 1
        return sum(products.get(x * x, 0) for x in squared_side)

    return count(nums1, nums2) + count(nums2, nums1)
