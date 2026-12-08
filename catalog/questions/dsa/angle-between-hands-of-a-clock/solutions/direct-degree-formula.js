function angleClock(hour, minutes) {
    const minAngle = minutes * 6.0;
    const hourAngle = (hour % 12) * 30.0 + minutes * 0.5;
    const diff = Math.abs(hourAngle - minAngle);
    return Math.min(diff, 360.0 - diff);
}
