def num_triplets(nums1: list[int], nums2: list[int]) -> int:
    def count_triplets(squared, pairs):
        products = {}  # product -> how many pairs of positions give it
        for j in range(len(pairs)):
            for k in range(j + 1, len(pairs)):
                product = pairs[j] * pairs[k]
                products[product] = products.get(product, 0) + 1
        total = 0
        for x in squared:
            square = x * x
            ways = products.get(square, 0)
            total += ways
        return total

    return count_triplets(nums1, nums2) + count_triplets(nums2, nums1)
