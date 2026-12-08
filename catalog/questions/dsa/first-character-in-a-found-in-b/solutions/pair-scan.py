def first_shared_index(a: str, b: str) -> int:
    for i in range(len(a)):
        for j in range(len(b)):
            if a[i] == b[j]:
                return i
    return -1
