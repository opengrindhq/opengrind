const KEY_SPAN = 131072;

function heapPush(h, x) {
    h.push(x);
    let i = h.length - 1;
    while (i > 0) {
        const p = (i - 1) >> 1;
        if (h[p] <= x) break;
        h[i] = h[p];
        i = p;
    }
    h[i] = x;
}

function heapPop(h) {
    const top = h[0];
    const last = h.pop();
    if (h.length > 0) {
        let i = 0;
        const n = h.length;
        while (true) {
            let c = 2 * i + 1;
            if (c >= n) break;
            if (c + 1 < n && h[c + 1] < h[c]) c++;
            if (h[c] >= last) break;
            h[i] = h[c];
            i = c;
        }
        h[i] = last;
    }
    return top;
}

class RecommendationIndex {
    constructor(ratings) {
        this.parent = [];
        this.heaps = [];
        for (let i = 0; i < ratings.length; i++) {
            this.parent.push(i);
            this.heaps.push([(1000000000 - ratings[i]) * KEY_SPAN + i]);
        }
    }

    find(x) {
        while (this.parent[x] !== x) {
            this.parent[x] = this.parent[this.parent[x]];
            x = this.parent[x];
        }
        return x;
    }

    addSimilarity(a, b) {
        let ra = this.find(a), rb = this.find(b);
        if (ra === rb) return false;
        if (this.heaps[ra].length < this.heaps[rb].length) {
            const t = ra;
            ra = rb;
            rb = t;
        }
        for (const key of this.heaps[rb]) heapPush(this.heaps[ra], key);
        this.heaps[rb] = [];
        this.parent[rb] = ra;
        return true;
    }

    recommend(movie, k) {
        const heap = this.heaps[this.find(movie)];
        const taken = [];
        const result = [];
        while (heap.length > 0 && result.length < k) {
            const key = heapPop(heap);
            taken.push(key);
            const id = key % KEY_SPAN;
            if (id !== movie) result.push(id);
        }
        for (const key of taken) heapPush(heap, key);
        return result;
    }
}
