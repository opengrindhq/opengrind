from functools import lru_cache


def is_scramble(s1: str, s2: str) -> bool:
    @lru_cache(maxsize=None)
    def same(a: int, b: int, length: int) -> bool:
        if s1[a:a + length] == s2[b:b + length]:
            return True
        if sorted(s1[a:a + length]) != sorted(s2[b:b + length]):
            return False
        for cut in range(1, length):
            if same(a, b, cut) and same(a + cut, b + cut, length - cut):
                return True
            if same(a, b + length - cut, cut) and same(a + cut, b, length - cut):
                return True
        return False

    return same(0, 0, len(s1))
