function minSensors(n, m, k) {
    const side = 2 * k + 1;
    return Math.ceil(n / side) * Math.ceil(m / side);
}
