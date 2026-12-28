def optimal_division(nums):
    n = len(nums)
    # For the numbers from i to j: the largest and smallest value brackets can give, and how to write each.
    largest = [[None] * n for _ in range(n)]
    smallest = [[None] * n for _ in range(n)]
    largest_text = [[""] * n for _ in range(n)]
    smallest_text = [[""] * n for _ in range(n)]
    for k in range(n):
        largest[k][k] = smallest[k][k] = nums[k]
        largest_text[k][k] = smallest_text[k][k] = str(nums[k])

    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            high, low = -1, float("inf")
            high_cut = low_cut = i
            # tried[cut] is the largest value when the last division comes right after position cut.
            tried = [None] * n
            # The last division: the numbers from i to cut, divided by the numbers from cut + 1 to j.
            for cut in range(i, j):
                tried[cut] = largest[i][cut] / smallest[cut + 1][j]
                small = smallest[i][cut] / largest[cut + 1][j]
                if tried[cut] > high:
                    high, high_cut = tried[cut], cut
                if small < low:
                    low, low_cut = small, cut
            largest[i][j] = high
            smallest[i][j] = low
            largest_text[i][j] = largest_text[i][high_cut] + "/" + wrap(smallest_text[high_cut + 1][j])
            smallest_text[i][j] = smallest_text[i][low_cut] + "/" + wrap(largest_text[low_cut + 1][j])
    return largest_text[0][n - 1]


def wrap(text):
    # A second part needs brackets only when it holds a division of its own.
    return "(" + text + ")" if "/" in text else text
