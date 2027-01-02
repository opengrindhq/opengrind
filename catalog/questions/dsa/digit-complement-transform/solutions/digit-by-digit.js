function digitComplement(n) {
    let rest = n;
    let total = 0, place = 1;
    while (rest > 0) {
        const digit = rest % 10;
        const mapped = 9 - digit;
        const added = mapped * place;
        total += added;
        place *= 10;
        rest = Math.floor(rest / 10);
    }
    return total;
}
