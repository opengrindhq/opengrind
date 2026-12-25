def find_relative_ranks(score: list[int]) -> list[str]:
    medals = ["Gold Medal", "Silver Medal", "Bronze Medal"]
    remaining = list(range(len(score)))  # the athletes with no label yet
    answer = [""] * len(score)
    for place in range(1, len(score) + 1):
        best = max(remaining, key=lambda i: score[i])
        remaining.remove(best)
        answer[best] = medals[place - 1] if place <= 3 else str(place)
    return answer
