class Solution {
    constructor(head) {
        this.values = [];
        for (let node = head; node; node = node.next) this.values.push(node.val);
    }

    getRandom() {
        return this.values[Math.floor(Math.random() * this.values.length)];
    }
}
