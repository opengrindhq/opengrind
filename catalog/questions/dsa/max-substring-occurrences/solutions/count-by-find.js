function maxOccurrences(arr, target) {
    let best = arr[0];
    let bestCount = -1;
    for (const s of arr) {
        let count = 0;
        let start = 0;
        let pos = s.indexOf(target, start);
        while (pos !== -1) {
            count++;
            start = pos + 1;
            pos = s.indexOf(target, start);
        }
        if (count > bestCount) {
            best = s;
            bestCount = count;
        }
    }
    return best;
}
