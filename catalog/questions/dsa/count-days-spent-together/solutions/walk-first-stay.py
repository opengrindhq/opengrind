MONTH_LENGTHS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def day_number(date):
    month, day = int(date[:2]), int(date[3:])
    before = sum(MONTH_LENGTHS[:month - 1])
    number = before + day
    return number


def count_days_together(arrive_alice, leave_alice, arrive_bob, leave_bob):
    alice_first, alice_last = day_number(arrive_alice), day_number(leave_alice)
    bob_first, bob_last = day_number(arrive_bob), day_number(leave_bob)
    shared = 0
    for day in range(alice_first, alice_last + 1):
        if bob_first <= day <= bob_last:
            shared += 1
    return shared
