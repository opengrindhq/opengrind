function numberOfChild(n, k) {
    const trip = 2 * (n - 1);
    const place = k % trip;
    return place <= n - 1 ? place : trip - place;
}
