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
        for (let a = this.parent[num]; a !== -1; a = this.parent[a]) {
            if (this.owner[a]) return false;
        }
        // Walk the whole subtree below num, collecting the locked nodes.
        const lockedBelow = [];
        const stack = [...this.children[num]];
        while (stack.length) {
            const node = stack.pop();
            if (this.owner[node]) lockedBelow.push(node);
            for (const c of this.children[node]) stack.push(c);
        }
        if (lockedBelow.length === 0) return false;
        for (const node of lockedBelow) this.owner[node] = 0;
        this.owner[num] = user;
        return true;
    }
}
