// Each half is a plain array: the front half's last item is the middle, and the back half's first item is the next one across.
class FrontMiddleBackQueue {
    constructor() {
        this.front = [];
        this.back = [];
    }

    rebalance() {
        if (this.front.length > this.back.length + 1) {
            this.back.unshift(this.front.pop());
        } else if (this.front.length < this.back.length) {
            this.front.push(this.back.shift());
        }
    }

    pushFront(val) {
        this.front.unshift(val);
        this.rebalance();
    }

    pushMiddle(val) {
        if (this.front.length === this.back.length) {
            this.front.push(val);
        } else {
            // The old middle moves across the cut, and the new item takes its place.
            this.back.unshift(this.front.pop());
            this.front.push(val);
        }
    }

    pushBack(val) {
        this.back.push(val);
        this.rebalance();
    }

    popFront() {
        if (this.front.length === 0) return -1;
        const val = this.front.shift();
        this.rebalance();
        return val;
    }

    popMiddle() {
        if (this.front.length === 0) return -1;
        const val = this.front.pop();
        this.rebalance();
        return val;
    }

    popBack() {
        let val;
        if (this.back.length > 0) {
            val = this.back.pop();
        } else if (this.front.length > 0) {
            val = this.front.pop();
        } else {
            return -1;
        }
        this.rebalance();
        return val;
    }
}
