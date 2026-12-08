function partitions(n) {
    const result = [];
    const current = [];
    function build(remaining, smallest) {
        if (remaining === 0) {
            result.push(current.slice());
            return;
        }
        for (let part = smallest; part <= remaining; part++) {
            current.push(part);
            build(remaining - part, part);
            current.pop();
        }
    }
    build(n, 1);
    return result;
}
