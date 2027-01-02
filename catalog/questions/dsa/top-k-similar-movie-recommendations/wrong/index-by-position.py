def top_k_recommendations(similar: list[list[int]], clicked: int, k: int) -> list[int]:
    # Wrong on purpose: reads the movie at each position, so a short list crashes.
    return [similar[clicked][i] for i in range(k)]
