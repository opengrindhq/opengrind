class Solution {
public:
    int beautifulNumbers(int l, int r) {
        int count = 0;
        for (int x = l; x <= r; x++) {
            int digitSum = 0, product = 1;
            int rest = x;
            while (rest > 0) {
                digitSum += rest % 10;
                product *= rest % 10;
                rest /= 10;
            }
            int remainder = product % digitSum;
            if (remainder == 0) count++;
        }
        return count;
    }
};
