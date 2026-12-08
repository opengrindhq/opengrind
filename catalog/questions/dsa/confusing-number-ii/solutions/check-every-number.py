def count_confusing_numbers(n: int) -> int:
    rotate = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
    count = 0
    for x in range(1, n + 1):
        text = str(x)
        if all(c in rotate for c in text):
            turned = int("".join(rotate[c] for c in reversed(text)))
            if turned != x:
                count += 1
    return count
