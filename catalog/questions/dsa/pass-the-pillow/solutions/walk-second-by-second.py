def pass_the_pillow(n: int, time: int) -> int:
    holder, direction = 1, 1
    for _ in range(time):
        if holder == n:
            direction = -1
        elif holder == 1:
            direction = 1
        holder += direction
    return holder
