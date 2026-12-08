def shortest_substrings(arr: list[str]) -> list[str]:
    answer = []
    for i, w in enumerate(arr):
        others = [arr[j] for j in range(len(arr)) if j != i]
        # Try each length in turn, checking every substring of w against every other string.
        found = []
        for length in range(1, len(w) + 1):
            for start in range(len(w) - length + 1):
                sub = w[start:start + length]
                if all(sub not in other for other in others):
                    found.append(sub)
            if found:
                break
        answer.append(min(found) if found else "")
    return answer
