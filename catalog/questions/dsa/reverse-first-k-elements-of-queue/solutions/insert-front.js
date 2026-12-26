function reverseFirstK(queue, k) {
    const out = [];
    for (let i = 0; i < k; i++) {
        out.unshift(queue[i]);
    }
    for (let i = k; i < queue.length; i++) {
        out.push(queue[i]);
    }
    return out;
}
