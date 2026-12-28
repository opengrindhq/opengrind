def shortest_substrings(arr: list[str]) -> list[str]:
    answer = []
    for i, w in enumerate(arr):
        # Try each length in turn, checking every substring of w against every other string.
        found = []
        for length in range(1, len(w) + 1):
            for start in range(len(w) - length + 1):
                end = start + length
                sub = w[start:end]
                # The first other string that contains sub, or -1 when none does.
                holder = next((j for j, other in enumerate(arr) if j != i and sub in other), -1)
                if holder < 0:
                    found.append(sub)
            if found:
                break
        answer.append(min(found) if found else "")
    return answer
