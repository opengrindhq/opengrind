function digitComplement(n) {
    let result = 0, place = 1;
    while (n > 0) {
        result += (9 - n % 10) * place;
        place *= 10;
        n = Math.floor(n / 10);
    }
    return result;
}
