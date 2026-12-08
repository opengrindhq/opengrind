def can_see_persons_count(heights):
    n = len(heights)
    answer = [0] * n
    for i in range(n):
        seen = 0
        tallest_between = 0
        for j in range(i + 1, n):
            if min(heights[i], heights[j]) > tallest_between:
                seen += 1
            tallest_between = max(tallest_between, heights[j])
        answer[i] = seen
    return answer
