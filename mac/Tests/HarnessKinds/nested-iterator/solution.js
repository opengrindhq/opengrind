class NestedIterator {
    constructor(nestedList) {
        this.out = [];
        const go = (xs) => {
            for (const x of xs) {
                if (x.isInteger()) this.out.push(x.getInteger());
                else go(x.getList());
            }
        };
        go(nestedList);
        this.out.reverse();
    }

    next() {
        return this.out.pop();
    }

    hasNext() {
        return this.out.length > 0;
    }
}
