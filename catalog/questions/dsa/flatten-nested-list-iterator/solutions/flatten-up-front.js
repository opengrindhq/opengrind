class NestedIterator {
    constructor(nestedList) {
        this.values = [];
        const walk = (items) => {
            for (const item of items) {
                if (item.isInteger()) this.values.push(item.getInteger());
                else walk(item.getList());
            }
        };
        walk(nestedList);
        this.values.reverse();
    }

    hasNext() {
        return this.values.length > 0;
    }

    next() {
        return this.values.pop();
    }
}
