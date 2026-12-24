class Solution {
    constructor(head) {
        this.head = head;
    }

    getRandom() {
        let count = 0;
        for (let node = this.head; node; node = node.next) count++;
        // Every position from 0 to count - 1 is equally likely.
        const steps = Math.floor(Math.random() * count);
        let node = this.head;
        for (let step = 1; step <= steps; step++) node = node.next;
        return node.val;
    }
}
