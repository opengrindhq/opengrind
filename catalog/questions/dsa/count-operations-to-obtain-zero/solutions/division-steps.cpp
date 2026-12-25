class Solution {
public:
    int countOperations(int num1, int num2) {
        int count = 0;
        while (num1 != 0 && num2 != 0) {
            int times;
            if (num1 >= num2) {
                // The smaller number fits this many times: one operation for each.
                times = num1 / num2;
                num1 %= num2;
            } else {
                times = num2 / num1;
                num2 %= num1;
            }
            count += times;
        }
        return count;
    }
};
