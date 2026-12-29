def min_days(times: list[int], orders: int) -> int:
    # Try every day in turn, counting the items finished by then.
    day = 0
    while True:
        day += 1
        done = [day // t for t in times]  # whole items each machine has finished
        made = sum(done)
        if made >= orders:
            return day
