def count_nice_sequences(arr: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(arr)
    filled = [-1]  # filled[position] is its value; index 0 is never used

    def fits(position, value):
        if arr[position - 1] != -1 and arr[position - 1] != value:
            return False
        for k in range(1, position):
            if position % k == 0 and value % k != filled[k]:
                return False
        return True

    def fill(position):
        if position > n:
            return 1
        count = 0
        for value in range(position):
            if fits(position, value):
                filled[position:] = [value]  # also drops what an earlier try put after it
                count += fill(position + 1)
        return count

    total = fill(1)
    return total % MOD
