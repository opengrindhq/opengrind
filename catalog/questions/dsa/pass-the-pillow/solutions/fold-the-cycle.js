function passThePillow(n, time) {
    const cycle = 2 * (n - 1);
    const t = time % cycle;
    return 1 + Math.min(t, cycle - t);
}
