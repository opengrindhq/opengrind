def sort_jumbled(mapping: list[int], nums: list[int]) -> list[int]:
    # Wrong on purpose: the new values are compared as text, so "10" sorts before "9".
    def mapped(x: int) -> str:
        return "".join(str(mapping[int(d)]) for d in str(x))

    return sorted(nums, key=mapped)
