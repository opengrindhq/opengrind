from bisect import bisect_right


def longest_obstacle_course_at_each_position(obstacles: list[int]) -> list[int]:
    # tails[k]: the lowest height that can end a course of length k + 1.
    tails = []
    answer = []
    for h in obstacles:
        # pos: the first kept height taller than h. Heights equal to h are passed: h can follow them.
        pos = bisect_right(tails, h)
        if pos == len(tails):
            tails.append(h)
        else:
            tails[pos] = h
        answer.append(pos + 1)
    return answer
