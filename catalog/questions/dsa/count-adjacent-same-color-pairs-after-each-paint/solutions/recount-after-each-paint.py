def color_the_array(n: int, queries: list[list[int]]) -> list[int]:
    colors = [0] * n
    answer = []
    for index, color in queries:
        colors[index] = color
        # One entry for each pair (j, j + 1): 1 when both cells are colored and their colors match.
        matches = []
        for j in range(n - 1):
            matches.append(1 if colors[j] and colors[j] == colors[j + 1] else 0)
        answer.append(sum(matches))
    return answer
