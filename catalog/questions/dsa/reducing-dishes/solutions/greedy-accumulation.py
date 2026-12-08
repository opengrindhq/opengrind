def max_satisfaction(satisfaction: list[int]) -> int:
    satisfaction.sort(reverse=True)
    running_sum = 0
    total = 0
    for score in satisfaction:
        if running_sum + score <= 0:
            break
        running_sum += score
        total += running_sum
    return total
