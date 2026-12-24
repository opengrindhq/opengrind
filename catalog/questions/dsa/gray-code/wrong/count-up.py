# Wrong on purpose: plain binary counting, which changes several bits at once (1 to 2, 3 to 4, and so on).
def gray_code(n):
    seq = [0]
    for i in range(1, 1 << n):
        changed = bin(i ^ seq[-1]).count("1")  # the bits this step flips: the rule allows only one
        seq.append(i)
    return seq
