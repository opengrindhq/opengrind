function rearrangeAlternating(arr) {
    const n = arr.length;
    for (let place = 0; place < n; place++) {
        const wantNonneg = place % 2 === 0;
        let found = -1;
        for (let j = place; j < n; j++) {
            if ((arr[j] >= 0) === wantNonneg) {
                found = j;
                break;
            }
        }
        if (found === -1) break;
        [arr[place], arr[found]] = [arr[found], arr[place]];
    }
    return arr;
}
