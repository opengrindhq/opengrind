from collections import Counter


def is_possible(nums):
    unused = Counter(nums)
    runs_ending = Counter()  # how many runs end at each value; every one already has three numbers
    for x in nums:
        left = unused[x]
        if left == 0:  # every copy is already booked by a run that started earlier
            continue
        unused[x] -= 1
        before = x - 1
        if runs_ending[before] > 0:  # join a run
            runs_ending[before] -= 1
            end = x
        else:  # start a run, and book the two numbers it needs
            middle = x + 1
            end = x + 2
            if unused[middle] == 0 or unused[end] == 0:
                return False
            unused[middle] -= 1
            unused[end] -= 1
        runs_ending[end] += 1
    return True
