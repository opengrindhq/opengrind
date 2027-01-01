from collections import Counter


def longest_common_prefix(words: list[str], k: int) -> list[int]:
    answer = []
    for w in range(len(words)):
        others = words[:w] + words[w + 1:]
        # Each prefix, with how many of the remaining words start with it.
        shared = Counter(word[:end] for word in others for end in range(1, len(word) + 1))
        longest = max((len(prefix) for prefix, count in shared.items() if count >= k), default=0)
        answer.append(longest)
    return answer
