function langford(n) {
    if (n % 4 !== 0 && n % 4 !== 3) return [-1];
    const slots = new Array(2 * n).fill(0);
    function place(k) {
        if (k === 0) return true;
        for (let start = 0; start < 2 * n - k - 1; start++) {
            if (slots[start] === 0 && slots[start + k + 1] === 0) {
                slots[start] = slots[start + k + 1] = k;
                if (place(k - 1)) return true;
                slots[start] = slots[start + k + 1] = 0;
            }
        }
        return false;
    }
    return place(n) ? slots : [-1];
}
