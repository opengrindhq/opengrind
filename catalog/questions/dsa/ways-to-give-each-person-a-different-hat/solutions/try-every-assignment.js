function numberWays(hats) {
    const n = hats.length;
    const taken = new Set();

    function place(person) {
        if (person === n) return 1;
        let total = 0;
        for (const hat of hats[person]) {
            if (!taken.has(hat)) {
                taken.add(hat);
                total += place(person + 1);
                taken.delete(hat);
            }
        }
        return total;
    }

    return place(0) % 1000000007;
}
