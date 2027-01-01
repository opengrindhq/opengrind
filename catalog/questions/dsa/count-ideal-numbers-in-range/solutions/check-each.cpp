class Solution {
public:
    int countIdealNumbersInRange(int low, int high) {
        int count = 0;
        for (int n = low; n <= high; n++) {
            int m = n;
            while (m % 3 == 0) m /= 3;
            while (m % 5 == 0) m /= 5;
            if (m == 1) count++;
        }
        return count;
    }
};
