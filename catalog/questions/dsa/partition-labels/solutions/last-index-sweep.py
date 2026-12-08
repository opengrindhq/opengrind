def partition_labels(s: str) -> list[int]:
    last = {ch: i for i, ch in enumerate(s)}
    sizes = []
    start = 0
    reach = 0
    for i, ch in enumerate(s):
        reach = max(reach, last[ch])
        if i == reach:
            sizes.append(i - start + 1)
            start = i + 1
    return sizes
