from bisect import bisect_right


def longest_obstacle_course_at_each_position(obstacles: list[int]) -> list[int]:
    # tails[L]: the smallest height that ends a course of length L + 1 seen so far.
    tails = []
    answer = []
    for h in obstacles:
        pos = bisect_right(tails, h)
        if pos == len(tails):
            tails.append(h)
        else:
            tails[pos] = h
        answer.append(pos + 1)
    return answer
