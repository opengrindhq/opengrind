class TreeLocks {
    constructor(parent) {
        this.parent = parent;
        this.children = parent.map(() => []);
        for (let node = 1; node < parent.length; node++) this.children[parent[node]].push(node);
        this.owner = new Array(parent.length).fill(0);  // 0 means unlocked; users are 1 and up
    }

    lock(num, user) {
        if (this.owner[num]) return false;
        this.owner[num] = user;
        return true;
    }

    unlock(num, user) {
        if (this.owner[num] !== user) return false;
        this.owner[num] = 0;
        return true;
    }

    upgrade(num, user) {
        if (this.owner[num]) return false;
        for (let ancestor = this.parent[num]; ancestor !== -1; ancestor = this.parent[ancestor]) {
            if (this.owner[ancestor]) return false;
        }
        // Walk the whole subtree below num, collecting the locked nodes.
        const lockedBelow = [];
        const waiting = [...this.children[num]];
        while (waiting.length) {
            const node = waiting.pop();
            if (this.owner[node]) lockedBelow.push(node);
            for (const child of this.children[node]) waiting.push(child);
        }
        if (lockedBelow.length === 0) return false;
        for (const node of lockedBelow) this.owner[node] = 0;
        this.owner[num] = user;
        return true;
    }
}
