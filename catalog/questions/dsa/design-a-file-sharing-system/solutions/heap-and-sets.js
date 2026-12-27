// JavaScript has no built-in heap, so this keeps a small binary min-heap in an array.
class FileSharing {
    constructor(m) {
        this.nextId = 1;          // smallest ID never given out
        this.freeIds = [];        // IDs given back and not yet reused, smallest on top
        this.owned = new Map();   // user ID -> the chunks that user owns
        this.owners = new Map();  // chunk -> the users who own it, the same facts the other way round
    }

    pushFree(x) {
        const h = this.freeIds;
        h.push(x);
        let i = h.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (h[p] <= h[i]) break;
            [h[p], h[i]] = [h[i], h[p]];
            i = p;
        }
    }

    popFree() {
        const h = this.freeIds;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            while (true) {
                const l = 2 * i + 1;
                const r = l + 1;
                let s = i;
                if (l < h.length && h[l] < h[s]) s = l;
                if (r < h.length && h[r] < h[s]) s = r;
                if (s === i) break;
                [h[s], h[i]] = [h[i], h[s]];
                i = s;
            }
        }
        return top;
    }

    join(ownedChunks) {
        const userId = this.freeIds.length > 0 ? this.popFree() : this.nextId++;
        const mine = new Set(ownedChunks);
        this.owned.set(userId, mine);
        for (const chunk of mine) {
            if (!this.owners.has(chunk)) this.owners.set(chunk, new Set());
            this.owners.get(chunk).add(userId);
        }
        return userId;
    }

    leave(userId) {
        const givenUp = this.owned.get(userId);
        for (const chunk of givenUp) {
            this.owners.get(chunk).delete(userId);
        }
        this.owned.delete(userId);
        this.pushFree(userId);
    }

    request(userId, chunkId) {
        // Read the owners before adding the user who asks.
        const holders = this.owners.has(chunkId)
            ? [...this.owners.get(chunkId)].sort((a, b) => a - b)
            : [];
        if (holders.length > 0) {
            this.owned.get(userId).add(chunkId);
            this.owners.get(chunkId).add(userId);
        }
        return holders;
    }
}
