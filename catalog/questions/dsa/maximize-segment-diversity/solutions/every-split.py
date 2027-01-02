def max_diversity(values: list[int], k: int) -> int:
    n = len(values)

    def best_from(start: int, parts: int) -> int:
        # Best total for the values from start to the end, cut into exactly `parts` parts.
        if parts == 1:
            best = len(set(values[start:]))
        else:
            best = 0
            seen = set()
            # The next part is values[start:end]. Leave one value for each later part.
            for end in range(start + 1, n - parts + 2):
                seen.add(values[end - 1])
                score = len(seen)
                best = max(best, score + best_from(end, parts - 1))
        result = best
        return result

    return best_from(0, k)
