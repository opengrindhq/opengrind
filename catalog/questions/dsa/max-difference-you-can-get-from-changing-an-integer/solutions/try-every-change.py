def max_diff(num: int) -> int:
    s = str(num)
    high = low = num
    for i, x in enumerate(s):
        results = [s.replace(x, y) for y in "0123456789"]
        # A result that starts with 0 is not allowed.
        allowed = [int(result) for result in results if result[0] != "0"]
        smallest = min(allowed)
        largest = max(allowed)
        low = min(low, smallest)
        high = max(high, largest)
    return high - low
