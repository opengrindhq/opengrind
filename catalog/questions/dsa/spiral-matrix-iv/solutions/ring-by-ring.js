function spiralMatrix(m, n, head) {
    const values = [];
    for (let node = head; node; node = node.next) {
        values.push(node.val);
    }
    const grid = Array.from({ length: m }, () => new Array(n).fill(-1));
    let top = 0, bottom = m - 1, left = 0, right = n - 1;
    let k = 0;
    while (top <= bottom && left <= right && k < values.length) {
        // One ring, clockwise from its top-left corner. Corners appear once.
        const ring = [];
        for (let c = left; c <= right; c++) ring.push([top, c]);
        for (let r = top + 1; r <= bottom; r++) ring.push([r, right]);
        if (top < bottom) {
            for (let c = right - 1; c >= left; c--) ring.push([bottom, c]);
        }
        if (left < right) {
            for (let r = bottom - 1; r > top; r--) ring.push([r, left]);
        }
        for (const [r, c] of ring) {
            if (k === values.length) break;
            grid[r][c] = values[k++];
        }
        top++;
        bottom--;
        left++;
        right--;
    }
    return grid;
}
