function countTrue(exp) {
    // BigInt, because a product of two counts can pass 2^53.
    const MOD = 1000000007n;
    const n = (exp.length + 1) / 2;  // number of operands
    // trueWays[i][j]: groupings of operands i through j that are true. falseWays: those that are false.
    const trueWays = Array.from({ length: n }, () => new Array(n).fill(0n));
    const falseWays = Array.from({ length: n }, () => new Array(n).fill(0n));
    for (let i = 0; i < n; i++) {
        if (exp[2 * i] === 'T') trueWays[i][i] = 1n;
        else falseWays[i][i] = 1n;
    }
    for (let span = 2; span <= n; span++) {
        for (let i = 0; i + span - 1 < n; i++) {
            const j = i + span - 1;
            for (let k = i; k < j; k++) {
                // The operator after operand k is evaluated last.
                const leftTrue = trueWays[i][k], leftFalse = falseWays[i][k];
                const rightTrue = trueWays[k + 1][j], rightFalse = falseWays[k + 1][j];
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
                trueWays[i][j] = (trueWays[i][j] + madeTrue) % MOD;
                falseWays[i][j] = (falseWays[i][j] + madeFalse) % MOD;
            }
        }
    }
    return Number(trueWays[0][n - 1]);
}
