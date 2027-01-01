function countMatchingTriplets(s) {
    const n = s.length;
    let total = 0;
    for (let m = 1; m < n; m++) { // the right piece starts at m, so j = m - 1
        let left = 0; // the letters of s[i..m-1], one bit each
        for (let i = m - 1; i >= 0; i--) {
            left |= 1 << (s.charCodeAt(i) - 97);
            let right = 0; // the letters of s[m..k], one bit each
            for (let k = m; k < n; k++) {
                right |= 1 << (s.charCodeAt(k) - 97);
                if (left === right) {
                    total++;
                }
            }
        }
    }
    return total;
}
