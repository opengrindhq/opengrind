class NestedIterator {
    constructor(nestedList) {
        this.root = nestedList;
        this.pos = 0; // how many integers have been returned
    }

    flatten() {
        const values = [];
        const walk = (items) => {
            for (const item of items) {
                if (item.isInteger()) values.push(item.getInteger());
                else walk(item.getList());
            }
        };
        walk(this.root);
        return values;
    }

    hasNext() {
        return this.pos < this.flatten().length;
    }

    next() {
        return this.flatten()[this.pos++];
    }
}
