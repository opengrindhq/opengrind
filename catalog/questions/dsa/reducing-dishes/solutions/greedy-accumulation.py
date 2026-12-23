def max_satisfaction(satisfaction: list[int]) -> int:
    satisfaction.sort(reverse=True)
    running_sum = 0
    total = 0
    for score in satisfaction:
        # What the total gains if this dish is served before all the chosen ones.
        new_sum = running_sum + score
        if new_sum <= 0:
            break
        running_sum = new_sum
        total += running_sum
    return total
