def color_the_array(n: int, queries: list[list[int]]) -> list[int]:
    colors = [0] * n
    answer = []
    for index, color in queries:
        colors[index] = color
        answer.append(sum(1 for j in range(n - 1) if colors[j] and colors[j] == colors[j + 1]))
    return answer
