function countTrue(exp) {
    // BigInt, because a product of two counts can pass 2^53.
    const MOD = 1000000007n;
    const n = (exp.length + 1) / 2;  // number of operands

    // How many groupings of operands i through j are true, and how many are false.
    function ways(i, j) {
        if (i === j) return exp[2 * i] === 'T' ? [1n, 0n] : [0n, 1n];
        let trueWays = 0n, falseWays = 0n;
        for (let k = i; k < j; k++) {
            // The operator after operand k is evaluated last.
            const [leftTrue, leftFalse] = ways(i, k);
            const [rightTrue, rightFalse] = ways(k + 1, j);
            const both = leftTrue * rightTrue;
            const onlyLeft = leftTrue * rightFalse;
            const onlyRight = leftFalse * rightTrue;
            const neither = leftFalse * rightFalse;
            const op = exp[2 * k + 1];
            let madeTrue, madeFalse;
            if (op === '&') {
                madeTrue = both;
                madeFalse = onlyLeft + onlyRight + neither;
            } else if (op === '|') {
                madeTrue = both + onlyLeft + onlyRight;
                madeFalse = neither;
            } else {
                madeTrue = onlyLeft + onlyRight;
                madeFalse = both + neither;
            }
            trueWays = (trueWays + madeTrue) % MOD;
            falseWays = (falseWays + madeFalse) % MOD;
        }
        return [trueWays, falseWays];
    }

    return Number(ways(0, n - 1)[0]);
}
