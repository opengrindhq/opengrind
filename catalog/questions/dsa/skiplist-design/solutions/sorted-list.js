class Node {
    constructor(val, next) {
        this.val = val;
        this.next = next;
    }
}

class Skiplist {
    constructor() {
        this.head = new Node(-1, null);  // smaller than every value, so every walk starts from it
    }

    // The last node whose value is below num.
    lastBelow(num) {
        let node = this.head;
        while (node.next !== null && node.next.val < num) node = node.next;
        return node;
    }

    search(target) {
        let at = this.head;
        while (at.next !== null && at.next.val < target) at = at.next;
        const found = at.next;  // the first value that is not below target
        return found !== null && found.val === target;
    }

    add(num) {
        const before = this.lastBelow(num);
        before.next = new Node(num, before.next);
    }

    erase(num) {
        const before = this.lastBelow(num);
        const target = before.next;
        if (target === null || target.val !== num) return false;
        before.next = target.next;
        return true;
    }
}
