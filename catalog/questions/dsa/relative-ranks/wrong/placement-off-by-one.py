def find_relative_ranks(score: list[int]) -> list[str]:
    # Wrong on purpose: places are counted from zero, so the fourth place is written as 3.
    medals = ["Gold Medal", "Silver Medal", "Bronze Medal"]
    order = sorted(range(len(score)), key=lambda i: score[i], reverse=True)
    answer = [""] * len(score)
    for place, i in enumerate(order):
        answer[i] = medals[place] if place < 3 else str(place)
    return answer
