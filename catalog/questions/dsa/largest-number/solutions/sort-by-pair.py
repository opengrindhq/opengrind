from functools import cmp_to_key


def largest_number(nums: list[int]) -> str:
    parts = [str(n) for n in nums]

    def by_join(a: str, b: str) -> int:
        ab, ba = a + b, b + a
        return -1 if ab > ba else (1 if ab < ba else 0)

    parts.sort(key=cmp_to_key(by_join))
    joined = "".join(parts)
    return "0" if joined[0] == "0" else joined
