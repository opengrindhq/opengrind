def maximum_sum(nums):
    top_two = {}
    answer = -1
    for x in nums:
        s = sum(int(d) for d in str(x))
        group = top_two.setdefault(s, [])
        group.append(x)
        group.sort(reverse=True)
        del group[2:]
        if len(group) == 2:
            answer = max(answer, group[0] + group[1])
    return answer
