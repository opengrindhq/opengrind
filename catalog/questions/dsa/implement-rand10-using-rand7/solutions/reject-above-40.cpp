class Solution {
public:
    Solution() {}

    int rand10() {
        while (true) {
            int x = (rand7() - 1) * 7 + rand7();
            if (x <= 40) return (x - 1) % 10 + 1;
        }
    }
};
