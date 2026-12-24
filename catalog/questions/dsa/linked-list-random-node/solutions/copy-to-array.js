class Solution {
    constructor(head) {
        this.values = [];
        for (let node = head; node; node = node.next) this.values.push(node.val);
    }

    getRandom() {
        const index = Math.floor(Math.random() * this.values.length);
        return this.values[index];
    }
}
