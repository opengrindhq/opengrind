def max_product_difference(nums: list[int]) -> int:
    big1 = big2 = 0
    INF = 10**9  # above every allowed value
    small1 = small2 = INF
    for x in nums:
        if x > big1:
            big1, big2 = x, big1
        elif x > big2:
            big2 = x
        if x < small1:
            small1, small2 = x, small1
        elif x < small2:
            small2 = x
    big_product = big1 * big2
    small_product = small1 * small2
    difference = big_product - small_product
    return difference
