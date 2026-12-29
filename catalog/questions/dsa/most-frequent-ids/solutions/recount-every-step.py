def most_frequent_i_ds(nums, freq):
    count = {}  # count[id] is how many copies of that ID there are now
    answer = []
    for x, f in zip(nums, freq):
        count[x] = count.get(x, 0) + f
        largest = max(count.values(), default=0)  # reads every count again
        answer.append(largest)
    return answer
