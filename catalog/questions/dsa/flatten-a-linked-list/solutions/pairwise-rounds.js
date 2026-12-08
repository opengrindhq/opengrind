function mergeChains(a, b) {
    let head = null;
    let tail = null;
    while (a && b) {
        let pick;
        if (a.val <= b.val) {
            pick = a;
            a = a.child;
        } else {
            pick = b;
            b = b.child;
        }
        if (!tail) head = pick;
        else tail.child = pick;
        tail = pick;
    }
    const rest = a || b;
    if (!tail) return rest;
    tail.child = rest;
    return head;
}

function flatten(head) {
    let chains = [];
    for (let node = head; node; node = node.next) chains.push(node);
    while (chains.length > 1) {
        const paired = [];
        for (let i = 0; i < chains.length; i += 2) {
            if (i + 1 < chains.length) paired.push(mergeChains(chains[i], chains[i + 1]));
            else paired.push(chains[i]);
        }
        chains = paired;
    }
    const values = [];
    for (let node = chains.length ? chains[0] : null; node; node = node.child) {
        values.push(node.val);
    }
    return values;
}
