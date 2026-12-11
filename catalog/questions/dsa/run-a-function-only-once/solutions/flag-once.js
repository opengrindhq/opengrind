class OnceWrapper {
    constructor() {
        this.ran = false;
    }

    /**
     * @param {number[]} args
     * @return {number[]}
     */
    call(args) {
        if (this.ran) return [];
        this.ran = true;
        return [args.reduce((total, x) => total + x, 0)];
    }
}
