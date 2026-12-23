def find_anagrams(s: str, p: str) -> list[int]:
    size = len(p)
    target = sorted(p)
    result = []
    for start in range(len(s) - size + 1):
        stretch = sorted(s[start:start + size])
        if stretch == target:
            result.append(start)
    return result
