def count_deployments(entries: list[str]) -> list[int]:
    # Wrong on purpose: looks for the word anywhere in the text instead of matching the whole entry.
    counts = [0, 0, 0]
    for entry in entries:
        if "success" in entry:
            counts[0] += 1
        elif "failed" in entry:
            counts[1] += 1
        else:
            counts[2] += 1
    return counts
