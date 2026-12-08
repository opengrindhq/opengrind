def top_k_recommendations(similar: list[list[int]], clicked: int, k: int) -> list[int]:
    # Wrong on purpose: reads the entry at each position by index, so a short list crashes.
    return [similar[clicked][i] for i in range(k)]
