function canSplit(s) {
    const n = s.length;
    for (let i = 1; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const front = s.slice(0, i), middle = s.slice(i, j), back = s.slice(j);
            if (
                (middle.includes(front) && back.includes(front)) ||
                (front.includes(middle) && back.includes(middle)) ||
                (front.includes(back) && middle.includes(back))
            ) {
                return true;
            }
        }
    }
    return false;
}
