const MAX_LEVEL = 16;

class Node {
    constructor(val, level) {
        this.val = val;
        this.next = new Array(level).fill(null);  // next[i] is the following node on list i
    }
}

class Skiplist {
    constructor() {
        this.head = new Node(-1, MAX_LEVEL);  // smaller than every value
    }

    // For each list, the last node whose value is below num.
    predecessors(num) {
        const update = new Array(MAX_LEVEL);
        let node = this.head;
        for (let lvl = MAX_LEVEL - 1; lvl >= 0; lvl--) {
            while (node.next[lvl] !== null && node.next[lvl].val < num) node = node.next[lvl];
            update[lvl] = node;
        }
        return update;
    }

    search(target) {
        let at = this.head;
        for (let lvl = MAX_LEVEL - 1; lvl >= 0; lvl--) {
            while (at.next[lvl] !== null && at.next[lvl].val < target) at = at.next[lvl];
        }
        const found = at.next[0];  // the first value that is not below target
        return found !== null && found.val === target;
    }

    add(num) {
        const update = this.predecessors(num);
        let level = 1;
        while (level < MAX_LEVEL && Math.random() < 0.5) level++;
        const node = new Node(num, level);
        for (let lvl = 0; lvl < level; lvl++) {
            node.next[lvl] = update[lvl].next[lvl];
            update[lvl].next[lvl] = node;
        }
    }

    erase(num) {
        const update = this.predecessors(num);
        const target = update[0].next[0];
        if (target === null || target.val !== num) return false;
        for (let lvl = 0; lvl < MAX_LEVEL; lvl++) {
            if (update[lvl].next[lvl] === target) update[lvl].next[lvl] = target.next[lvl];
        }
        return true;
    }
}
