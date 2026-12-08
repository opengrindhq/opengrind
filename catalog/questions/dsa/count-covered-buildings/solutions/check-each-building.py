def count_covered(n: int, xs: list[int], ys: list[int]) -> int:
    count = 0
    for i in range(len(xs)):
        left = right = above = below = False
        for j in range(len(xs)):
            if j == i:
                continue
            if ys[j] == ys[i]:
                if xs[j] < xs[i]:
                    left = True
                else:
                    right = True
            elif xs[j] == xs[i]:
                if ys[j] > ys[i]:
                    above = True
                else:
                    below = True
        if left and right and above and below:
            count += 1
    return count
