def color_the_array(n: int, queries: list[list[int]]) -> list[int]:
    colors = [0] * n
    same_pairs = 0
    answer = []

    def matched(j: int) -> int:
        # 1 when cells j and j + 1 both exist, both are colored and their colors match.
        return 1 if 0 <= j < n - 1 and colors[j] and colors[j] == colors[j + 1] else 0

    for index, color in queries:
        # Only the two pairs that touch the painted cell can change.
        same_pairs -= matched(index - 1) + matched(index)
        colors[index] = color
        same_pairs += matched(index - 1) + matched(index)
        answer.append(same_pairs)
    return answer
