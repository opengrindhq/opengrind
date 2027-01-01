def color_the_array(n: int, queries: list[list[int]]) -> list[int]:
    colors = [0] * n
    same_pairs = 0
    answer = []

    def matched(j: int) -> int:
        # 1 when cells j and j + 1 both exist, both are colored and their colors match.
        return 1 if 0 <= j < n - 1 and colors[j] and colors[j] == colors[j + 1] else 0

    for index, color in queries:
        # Only the pairs that touch the painted cell can change: at most two.
        lost = matched(index - 1) + matched(index)
        colors[index] = color
        gained = matched(index - 1) + matched(index)
        same_pairs += gained - lost
        answer.append(same_pairs)
    return answer
