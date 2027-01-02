function totalItems(x, y, z) {
    const paid = Math.floor(z / y);
    const free = Math.floor(paid / x);  // only paid items earn a free one
    const total = paid + free;
    return total;
}
