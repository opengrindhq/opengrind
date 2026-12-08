function findRate(principal, difference) {
    return Math.round(Math.sqrt(difference * 10000 / principal));
}
