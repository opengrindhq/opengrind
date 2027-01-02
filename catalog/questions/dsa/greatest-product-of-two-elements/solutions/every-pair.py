def greatest_product_pair(arr: list[int]) -> int:
    values = set(arr)
    best = -1
    for i in range(len(arr) - 1):
        for j in range(i + 1, len(arr)):
            product = arr[i] * arr[j]
            if product in values and product > best:
                best = product
    return best
