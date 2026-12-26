def sort_jumbled(mapping: list[int], nums: list[int]) -> list[int]:
    def mapped(x: int) -> int:
        return int("".join(str(mapping[int(d)]) for d in str(x)))

    out: list[int] = []
    for x in nums:
        value = mapped(x)
        k = len(out)
        # Move left past every earlier number with a larger new value; equal new values stay put.
        while k > 0 and mapped(out[k - 1]) > value:
            k -= 1
        out.insert(k, x)
    return out
