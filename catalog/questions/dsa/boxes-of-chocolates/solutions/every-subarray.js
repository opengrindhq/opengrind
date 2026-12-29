function maxEqualShare(boxes, k) {
    let best = -1;  // the largest total that divides evenly
    const n = boxes.length;
    for (let start = 0; start < n; start++) {
        let total = 0;
        for (let end = start; end < n; end++) {
            total += boxes[end];
            const leftover = total % k;
            if (leftover === 0 && total > best) {
                best = total;
            }
        }
    }
    return best >= 0 ? best / k : -1;
}
