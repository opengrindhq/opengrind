/**
 * @param {number} n
 * @param {number[][]} requirements
 * @return {number}
 */
function numberOfPermutations(n, requirements) {
    const MOD = 1000000007;
    const perm = [];
    const used = new Array(n).fill(false);
    let count = 0;

    function check() {
        // soFar[i] is how many inversions the values up to position i have.
        const soFar = [];
        let inversions = 0;
        for (let i = 0; i < n; i++) {
            for (let j = 0; j < i; j++) {
                if (perm[j] > perm[i]) inversions++;
            }
            soFar.push(inversions);
        }
        let fits = true;
        for (const [end, cnt] of requirements) {
            if (soFar[end] !== cnt) fits = false;
        }
        if (fits) count = (count + 1) % MOD;
    }

    function place() {
        if (perm.length === n) {
            check();
            return;
        }
        for (let value = 0; value < n; value++) {
            if (used[value]) continue;
            used[value] = true;
            perm.push(value);
            place();
            perm.pop();
            used[value] = false;
        }
    }

    place();
    return count;
}
