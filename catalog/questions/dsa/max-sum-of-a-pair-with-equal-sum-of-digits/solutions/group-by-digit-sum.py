def maximum_sum(nums):
    top_two = {}
    answer = -1
    for x in nums:
        s = sum(int(d) for d in str(x))
        group = top_two.setdefault(s, [])
        group.append(x)
        group.sort(reverse=True)
        dropped = None
        if len(group) > 2:
            dropped = group.pop()  # a better pair never needs the smallest of three
        if len(group) == 2:
            total = group[0] + group[1]
            answer = max(answer, total)
    return answer
