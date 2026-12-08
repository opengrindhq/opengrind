function totalItems(x, y, z) {
    const paid = Math.floor(z / y);
    return paid + Math.floor(paid / x);
}
