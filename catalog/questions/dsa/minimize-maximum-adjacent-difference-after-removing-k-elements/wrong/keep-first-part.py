def min_max_gap(values: list[int], k: int) -> int:
    # Wrong on purpose: drop the k largest values instead of choosing which run to keep.
    kept = values[: len(values) - k]
    return max(kept[i + 1] - kept[i] for i in range(len(kept) - 1))
