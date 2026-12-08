from collections import Counter


def is_possible(nums):
    unused = Counter(nums)
    runs_ending = Counter()  # how many open runs end at each value
    for x in nums:
        if unused[x] == 0:  # already placed inside a run that started earlier
            continue
        unused[x] -= 1
        if runs_ending[x - 1] > 0:
            runs_ending[x - 1] -= 1
            runs_ending[x] += 1
        elif unused[x + 1] > 0 and unused[x + 2] > 0:
            unused[x + 1] -= 1
            unused[x + 2] -= 1
            runs_ending[x + 2] += 1
        else:
            return False
    return True
