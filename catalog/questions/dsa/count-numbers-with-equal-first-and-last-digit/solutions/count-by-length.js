function countEqualEnds(low, high) {
    function countWithEnds(bound, d, a) {
        let ways = 0;
        for (let i = 0; i < d; i++) {
            const top = Number(bound[i]);
            let completions = 1;
            for (let j = i + 1; j < d - 1; j++) completions *= 10;
            if (i === 0 || i === d - 1) {
                if (a < top) ways += completions;
                if (a !== top) return ways;
            } else {
                ways += top * completions;
            }
        }
        return ways + 1;
    }

    function countUpTo(n) {
        if (n <= 0) return 0;
        const s = String(n);
        const len = s.length;
        let total = 0;
        for (let d = 1; d <= len; d++) {
            const bound = d === len ? s : '9'.repeat(d);
            // One count for each first digit, 1 to 9.
            const counts = [];
            for (let a = 1; a <= 9; a++) counts.push(countWithEnds(bound, d, a));
            for (const ways of counts) total += ways;
        }
        return total;
    }

    return countUpTo(high) - countUpTo(low - 1);
}
