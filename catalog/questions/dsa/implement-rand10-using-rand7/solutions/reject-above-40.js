class Solution {
    constructor() {}

    rand10() {
        for (;;) {
            const a = rand7();
            const b = rand7();
            const x = (a - 1) * 7 + b; // every number from 1 to 49 is equally likely
            if (x <= 40) return (x - 1) % 10 + 1; // four full rows of ten
        }
    }
}
