from bisect import bisect_left


def longest_obstacle_course_at_each_position(obstacles: list[int]) -> list[int]:
    # Wrong on purpose: an obstacle equal to the one before it starts a new course instead of extending it.
    tails = []
    answer = []
    for h in obstacles:
        pos = bisect_left(tails, h)
        if pos == len(tails):
            tails.append(h)
        else:
            tails[pos] = h
        answer.append(pos + 1)
    return answer
