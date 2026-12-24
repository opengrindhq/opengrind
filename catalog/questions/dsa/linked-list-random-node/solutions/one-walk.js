class Solution {
    constructor(head) {
        this.head = head;
    }

    getRandom() {
        let answer = null;
        let seen = 0;
        for (let node = this.head; node; node = node.next) {
            seen++;
            // The newest node takes the answer with chance one over the number of nodes seen so far.
            const draw = 1 + Math.floor(Math.random() * seen);
            if (draw === 1) answer = node;
        }
        return answer.val;
    }
}
