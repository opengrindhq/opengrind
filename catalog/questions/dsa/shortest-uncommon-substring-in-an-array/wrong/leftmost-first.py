def shortest_substrings(arr):
    # Wrong on purpose: takes the leftmost shortest uncommon substring instead of the alphabetically smallest.
    answer = []
    for i, w in enumerate(arr):
        others = arr[:i] + arr[i + 1:]
        best = ""
        for length in range(1, len(w) + 1):
            for start in range(len(w) - length + 1):
                sub = w[start:start + length]
                if not any(sub in other for other in others):
                    best = sub
                    break
            if best:
                break
        answer.append(best)
    return answer
