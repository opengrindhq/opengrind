# Wrong on purpose: plain binary counting, which changes several bits at once (1 to 2, 3 to 4, and so on).
def gray_code(n):
    return list(range(1 << n))
