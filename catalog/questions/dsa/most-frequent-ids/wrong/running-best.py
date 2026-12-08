def most_frequent_i_ds(nums, freq):
    # Wrong on purpose: keeps the best count ever seen, so it never falls when the leading ID loses copies or runs out.
    count = {}
    best = 0
    answer = []
    for x, f in zip(nums, freq):
        count[x] = count.get(x, 0) + f
        best = max(best, count[x])
        answer.append(best)
    return answer
