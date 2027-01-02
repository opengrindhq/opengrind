function totalItems(x, y, z) {
    let coins = z;
    let paid = 0, free = 0;
    let toward = 0;  // paid items since the last free one
    while (coins >= y) {
        coins -= y;
        paid++;
        toward++;
        if (toward === x) {
            free++;
            toward = 0;
        }
    }
    return paid + free;
}
