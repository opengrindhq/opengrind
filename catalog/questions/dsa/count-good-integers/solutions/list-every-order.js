// Every n-digit palindrome divisible by k. The first half decides the rest.
function kPalindromes(n, k) {
    const half = Math.floor((n + 1) / 2);
    const found = [];
    for (let first = 10 ** (half - 1); first < 10 ** half; first++) {
        const s = String(first);
        const back = s.slice(0, Math.floor(n / 2));
        const palindrome = s + back.split('').reverse().join('');
        if (Number(palindrome) % k === 0) found.push(palindrome);
    }
    return found;
}

// Each different order of the digits, once: put the next digit into every gap.
function everyOrder(digits) {
    let orders = new Set(['']);
    for (const d of digits) {
        const longer = new Set();
        for (const order of orders) {
            for (let gap = 0; gap <= order.length; gap++) {
                longer.add(order.slice(0, gap) + d + order.slice(gap));
            }
        }
        orders = longer;
    }
    return orders;
}

/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function countGoodIntegers(n, k) {
    const good = new Set();
    for (const palindrome of kPalindromes(n, k)) {
        for (const order of everyOrder(palindrome)) {
            if (order[0] !== '0') good.add(order);
        }
    }
    return good.size;
}
