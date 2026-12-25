function angleClock(hour, minutes) {
    const minuteAngle = minutes * 6.0;
    const hourAngle = (hour % 12) * 30.0 + minutes * 0.5;
    const gap = Math.abs(hourAngle - minuteAngle);
    return Math.min(gap, 360.0 - gap);
}
