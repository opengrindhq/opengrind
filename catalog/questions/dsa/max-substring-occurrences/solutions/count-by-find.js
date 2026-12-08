function maxOccurrences(arr, target) {
    let best = arr[0];
    let bestCount = -1;
    for (const s of arr) {
        let count = 0;
        let pos = s.indexOf(target);
        while (pos !== -1) {
            count++;
            pos = s.indexOf(target, pos + 1);
        }
        if (count > bestCount) {
            best = s;
            bestCount = count;
        }
    }
    return best;
}
