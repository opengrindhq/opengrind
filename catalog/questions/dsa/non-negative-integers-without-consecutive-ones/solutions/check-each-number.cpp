class Solution {
public:
    int findIntegers(int n) {
        int count = 0;
        for (int x = 0; x <= n; x++) {
            int shifted = x >> 1;
            int clash = x & shifted;  // a 1 here means x has two 1s side by side
            if (clash == 0) count++;
        }
        return count;
    }
};
