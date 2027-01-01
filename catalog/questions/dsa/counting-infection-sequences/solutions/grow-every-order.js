function numberOfSequence(n, sick) {
    const MOD = 1000000007;
    const total = n - sick.length;
    let orders = [[]];
    for (let turn = 1; turn <= total; turn++) {
        const longer = [];
        for (const order of orders) {
            const caught = new Array(n).fill(false);
            for (const person of sick) caught[person] = true;
            for (const person of order) caught[person] = true;
            for (let person = 0; person < n; person++) {
                const leftSick = person > 0 && caught[person - 1];
                const rightSick = person + 1 < n && caught[person + 1];
                if (!caught[person] && (leftSick || rightSick)) longer.push([...order, person]);
            }
        }
        orders = longer;
    }
    return orders.length % MOD;
}
