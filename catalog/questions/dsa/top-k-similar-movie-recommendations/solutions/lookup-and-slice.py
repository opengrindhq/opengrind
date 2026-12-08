def top_k_recommendations(similar: list[list[int]], clicked: int, k: int) -> list[int]:
    return similar[clicked][:k]
