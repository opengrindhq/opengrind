def color_the_array(n: int, queries: list[list[int]]) -> list[int]:
    # Slip: the pairs a recolored cell used to make are never taken away.
    colors = [0] * n
    same_pairs = 0
    answer = []
    for index, color in queries:
        colors[index] = color
        for j in (index - 1, index):
            if 0 <= j < n - 1 and colors[j] and colors[j] == colors[j + 1]:
                same_pairs += 1
        answer.append(same_pairs)
    return answer
