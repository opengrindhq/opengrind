def angle_clock(hour: int, minutes: int) -> float:
    # One tick on the rim is one minute. The hour hand crosses 5 ticks an hour, one every 12 minutes.
    hour_ticks = (hour % 12) * 5.0 + minutes / 12.0
    gap_ticks = abs(hour_ticks - minutes)
    gap = gap_ticks * 6.0
    return min(gap, 360.0 - gap)
