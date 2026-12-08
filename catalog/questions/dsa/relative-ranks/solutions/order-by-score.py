def find_relative_ranks(score: list[int]) -> list[str]:
    medals = ["Gold Medal", "Silver Medal", "Bronze Medal"]
    # Each athlete's index goes with the score, so the labels can be written back to the right entry.
    order = sorted(range(len(score)), key=lambda i: score[i], reverse=True)
    answer = [""] * len(score)
    for place, i in enumerate(order, start=1):
        answer[i] = medals[place - 1] if place <= 3 else str(place)
    return answer
