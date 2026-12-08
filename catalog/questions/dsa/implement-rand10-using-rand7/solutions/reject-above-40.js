class Solution {
    constructor() {}

    rand10() {
        for (;;) {
            const x = (rand7() - 1) * 7 + rand7();
            if (x <= 40) return (x - 1) % 10 + 1;
        }
    }
}
