function lenLongestFibSubseq(arr) {
    const n = arr.length;
    let best = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            let a = arr[i], b = arr[j], last = j, length = 2;
            while (true) {
                const want = a + b;
                let k = last + 1;
                while (k < n && arr[k] < want) k++;
                if (k === n || arr[k] !== want) break;
                length++;
                last = k;
                a = b;
                b = want;
            }
            if (length >= 3) best = Math.max(best, length);
        }
    }
    return best;
}
