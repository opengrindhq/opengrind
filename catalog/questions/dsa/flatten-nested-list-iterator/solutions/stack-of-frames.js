class NestedIterator {
    constructor(nestedList) {
        // Each frame is a list we are inside, and how many of its items are passed.
        this.frames = [{ items: nestedList, at: 0 }];
    }

    hasNext() {
        while (this.frames.length) {
            const top = this.frames[this.frames.length - 1];
            if (top.at === top.items.length) {
                this.frames.pop();
                continue;
            }
            const item = top.items[top.at];
            if (item.isInteger()) return true;
            top.at++; // pass the sublist before stepping into it
            this.frames.push({ items: item.getList(), at: 0 });
        }
        return false;
    }

    next() {
        this.hasNext();
        const top = this.frames[this.frames.length - 1];
        return top.items[top.at++].getInteger();
    }
}
