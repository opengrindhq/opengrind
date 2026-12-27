class FrontMiddleBackQueue {
    constructor() {
        this.items = [];
    }

    pushFront(val) {
        const place = 0;
        this.items.splice(place, 0, val);
    }

    pushMiddle(val) {
        const place = Math.floor(this.items.length / 2);
        this.items.splice(place, 0, val);
    }

    pushBack(val) {
        const place = this.items.length;
        this.items.splice(place, 0, val);
    }

    popFront() {
        if (this.items.length === 0) return -1;
        const place = 0;
        return this.items.splice(place, 1)[0];
    }

    popMiddle() {
        if (this.items.length === 0) return -1;
        const place = Math.floor((this.items.length - 1) / 2);  // the frontmost of the two middle items when the count is even
        return this.items.splice(place, 1)[0];
    }

    popBack() {
        if (this.items.length === 0) return -1;
        const place = this.items.length - 1;
        return this.items.splice(place, 1)[0];
    }
}
