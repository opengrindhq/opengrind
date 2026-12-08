function secondLargest(arr) {
    let hasTop = false, hasSecond = false;
    let top = 0, second = 0;
    for (const x of arr) {
        if (!hasTop || x > top) {
            if (hasTop) {
                second = top;
                hasSecond = true;
            }
            top = x;
            hasTop = true;
        } else if (x < top && (!hasSecond || x > second)) {
            second = x;
            hasSecond = true;
        }
    }
    return hasSecond ? second : -1;
}
