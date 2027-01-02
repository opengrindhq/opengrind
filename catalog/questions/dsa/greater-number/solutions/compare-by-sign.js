function greaterNumber(a, b) {
    const aBelow = a < 0;
    const bBelow = b < 0;
    const aSize = Math.abs(a); // how far a is from zero
    const bSize = Math.abs(b);
    let greater;
    if (aBelow && bBelow) {
        greater = aSize <= bSize ? a : b; // both below zero: the nearer one
    } else if (aBelow) {
        greater = b;
    } else if (bBelow) {
        greater = a;
    } else {
        greater = aSize >= bSize ? a : b; // neither below zero: the farther one
    }
    return greater;
}
