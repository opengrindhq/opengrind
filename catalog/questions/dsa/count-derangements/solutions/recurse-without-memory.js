/**
 * @param {number} n
 * @return {number}
 */
function countDerangements(n) {
    const MOD = 1000000007;

    function derangements(k) {
        if (k === 0) return 1;
        if (k === 1) return 0;
        // Take item k out and put the item in the last place back where k was. Either no item is in its
        // own place now, or only that one is, and the other k - 2 are not.
        const one_smaller = derangements(k - 1);
        const two_smaller = derangements(k - 2);
        const places = k - 1;  // item k can take any place but its own
        const total = (places * (one_smaller + two_smaller)) % MOD;
        return total;
    }

    return derangements(n);
}
