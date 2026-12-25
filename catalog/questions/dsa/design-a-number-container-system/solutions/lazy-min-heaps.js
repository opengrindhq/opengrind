// A small binary min-heap of numbers.
class MinHeap {
    constructor() {
        this.items = [];
    }

    size() {
        return this.items.length;
    }

    top() {
        return this.items[0];
    }

    push(value) {
        const a = this.items;
        a.push(value);
        let i = a.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (a[parent] <= a[i]) break;
            [a[parent], a[i]] = [a[i], a[parent]];
            i = parent;
        }
    }

    pop() {
        const a = this.items;
        const last = a.pop();
        if (a.length === 0) return last;
        const top = a[0];
        a[0] = last;
        let i = 0;
        for (;;) {
            const left = 2 * i + 1;
            const right = left + 1;
            let smallest = i;
            if (left < a.length && a[left] < a[smallest]) smallest = left;
            if (right < a.length && a[right] < a[smallest]) smallest = right;
            if (smallest === i) break;
            [a[smallest], a[i]] = [a[i], a[smallest]];
            i = smallest;
        }
        return top;
    }
}

class NumberContainers {
    constructor() {
        this.numberAt = new Map();  // index -> the number it holds now
        this.heaps = new Map();     // number -> min-heap of indices that held it (some may be stale)
    }

    change(index, number) {
        this.numberAt.set(index, number);
        if (!this.heaps.has(number)) this.heaps.set(number, new MinHeap());
        this.heaps.get(number).push(index);
    }

    find(number) {
        const heap = this.heaps.get(number);
        if (!heap) return -1;
        while (heap.size() > 0) {
            const top = heap.top();
            const now = this.numberAt.get(top);
            if (now === number) return top;
            heap.pop();  // stale: this index holds something else now
        }
        return -1;
    }
}
