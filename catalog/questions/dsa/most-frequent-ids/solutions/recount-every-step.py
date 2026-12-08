def most_frequent_i_ds(nums, freq):
    count = {}
    answer = []
    for x, f in zip(nums, freq):
        count[x] = count.get(x, 0) + f
        answer.append(max(count.values(), default=0))
    return answer
