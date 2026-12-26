class ProgressionArray {
    constructor(arr) {
        this.arr = arr.slice();
    }

    update(l, r, val) {
        for (let i = l - 1; i < r; i++) {
            this.arr[i] += val + (i - (l - 1));
        }
    }

    rangeSum(l, r) {
        let total = 0;
        for (let i = l - 1; i < r; i++) {
            total += this.arr[i];
        }
        return total;
    }
}
