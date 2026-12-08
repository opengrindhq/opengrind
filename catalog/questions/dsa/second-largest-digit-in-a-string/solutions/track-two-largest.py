def second_highest(s):
    largest = -1
    second = -1
    for ch in s:
        if ch.isdigit():
            d = int(ch)
            if d > largest:
                second = largest
                largest = d
            elif d < largest and d > second:
                second = d
    return second
